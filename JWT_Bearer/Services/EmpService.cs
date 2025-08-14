using JWT_Bearer.Data;
using JWT_Bearer.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace JWT_Bearer.Services {
    public class EmpService {

        private readonly AppDbContext _appDbContext;

        private readonly JwtTokenHelperService _jwtHelper;
        public EmpService(AppDbContext appDbContext, JwtTokenHelperService jwtHelper) {
            _appDbContext = appDbContext;
            _jwtHelper = jwtHelper;
        }

        public void RegisterNewUser(Emp obj) {

            var salt = Hasher.GenerateSalt();

            var hashedPassword = Hasher.HashPassword(salt, obj.Password);

            obj.PasswordSalt = salt;
            obj.Password = hashedPassword;
            obj.Token = Guid.NewGuid().ToString();
           
            _appDbContext.Emp.Add(obj);
            _appDbContext.SaveChanges();

        }



        public string Userlogin(string userName, string userPassword) {
            var user = new Emp();
           
            if (!string.IsNullOrWhiteSpace(userName) && !string.IsNullOrEmpty(userPassword))
            {
                var emp = _appDbContext.Emp.FirstOrDefault(r => r.UserName == userName);
                if (emp != null && emp.PasswordSalt != null)
                {
                    // decryption password
                    var hashedPassword = Hasher.HashPassword(emp.PasswordSalt, userPassword);
                    if (hashedPassword == emp.Password)
                    {
                        // JWT token generate 
                        string jwtToken = _jwtHelper.GenerateJwtToken(userName, userPassword);

                        //  DB me token update
                        emp.Token = jwtToken;
                        _appDbContext.SaveChanges();

                        return jwtToken;
                    }

                    return null;
                }
            }
            return null;
        }

   
    }


    public static class Hasher {
        // See: https://docs.microsoft.com/en-us/aspnet/core/security/data-protection/consumer-apis/password-hashing?view=aspnetcore-2.2

        public static string GenerateSalt() {
            // generate a 128-bit salt using a secure PRNG
            byte[] salt = new byte[128 / 8];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return Convert.ToBase64String(salt);
        }

        public static string HashPassword(string strSalt, string password) {
            byte[] salt = Convert.FromBase64String(strSalt);

            // derive a 256-bit subkey (use HMACSHA1 with 10,000 iterations)
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            return hashed;
        }
    }


    public class PasswordService  {
        private const int SaltSize = 16; // 128-bit
        private const int KeySize = 32;  // 256-bit
        private const int Iterations = 100_000;

        public (string Hash, string Salt) HashPassword(string password) {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(KeySize);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public bool Verify(string password, string hashBase64, string saltBase64) {
            var salt = Convert.FromBase64String(saltBase64);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(KeySize);
            var stored = Convert.FromBase64String(hashBase64);
            return CryptographicOperations.FixedTimeEquals(computed, stored);
        }
    }
}
