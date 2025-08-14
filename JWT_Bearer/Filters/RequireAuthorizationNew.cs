using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
namespace JWT_Bearer.Filters {
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class RequireAuthorizationNew : Attribute, IAuthorizationFilter {
        /// <summary>
        /// Optional custom Bearer key(s). If not provided, the default from config will be used.
        /// Multiple keys can be comma-separated.
        /// </summary>
        public string BearerKey { get; set; }

        /// <summary>
        /// If true, a valid JWT must also be present in "Token" header.
        /// </summary>
        public bool IsJWTrequired { get; set; }

        public void OnAuthorization(AuthorizationFilterContext context) {


            context.HttpContext.Items["RequestId"] = Guid.NewGuid().ToString();
            string defaultAuthorizationValue = GlobalSettings.AuthorizationBearer;
            string authHeaderValue = context.HttpContext.Request.Headers["Authorization"].ToString();

            var config = context.HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration;
            //var userService = context.HttpContext.RequestServices.GetService(typeof(IUserService)) as IUserService;

            if (config == null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            bool authorizationEnabled = GlobalSettings.AuthorizationEnabled;
            if (!authorizationEnabled)
            {
                return; 
            }


            // // Read additional keys
            var bearerAuthorizeValues = new List<string>();
            if (!string.IsNullOrWhiteSpace(BearerKey))
            {
                foreach (var key in BearerKey.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var val = config[key];
                    if (!string.IsNullOrWhiteSpace(val))
                        bearerAuthorizeValues.Add(val);
                }
            }

            // Read Authorization header
            context.HttpContext.Request.Headers.TryGetValue("Authorization", out StringValues authHeader);

            bool authorization = false;
            bool jwtAuthorization = false;

            if (authHeader.Count > 0 &&
                (authHeader.First() == defaultAuthorizationValue ||
                 bearerAuthorizeValues.Contains(authHeader.First())))
            {
                authorization = true;
            }

            if (authorization)
            {
                if (IsJWTrequired)
                {
                    //if (!string.IsNullOrWhiteSpace(jwtToken) && ValidateJwt(jwtToken, config["Jwt:Key"]))
                    //{
                    //    //var userObj = userService?.GetUserInfoByToken(jwtToken);
                    //    //if (userObj != null && userObj.Id > 0)
                    //    //{
                    //    //    context.HttpContext.Items["LoggedUserId"] = userObj.Id;
                    //    //    context.HttpContext.Items["UserDto"] = userObj;
                    //    //    jwtAuthorization = true;
                    //    //}
                    //}
                } else
                {
                    jwtAuthorization = true;
                }
            }

            if (authorization && jwtAuthorization)
            {
                context.HttpContext.Response.Headers.Add("AuthStatus", "Authorized");
                return;
            } else
            {
                if (!authorization)
                    context.HttpContext.Response.Headers.Add("AuthStatus", "NotAuthorized");
                if (!jwtAuthorization)
                    context.HttpContext.Response.Headers.Add("AuthJWTStatus", "NotAuthorized");

                // If custom BearerKey is set, return 403 Forbidden
                if (!string.IsNullOrWhiteSpace(BearerKey))
                    context.Result = new ForbidResult();
                else
                    context.Result = new UnauthorizedResult();
            }
        }

        private bool ValidateJwtold(string token, string secret) {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(secret);
                tokenHandler.ValidateToken(token, new TokenValidationParameters {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return validatedToken != null;
            } catch
            {
                return false;
            }
        }
    }
}