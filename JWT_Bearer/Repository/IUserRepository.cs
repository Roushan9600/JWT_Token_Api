using JWT_Bearer.Models;

namespace JWT_Bearer.Repository {
    public interface IUserRepository {
        Users? GetUserById(int userId);
        Users AddUser(Users user);
    }
}
