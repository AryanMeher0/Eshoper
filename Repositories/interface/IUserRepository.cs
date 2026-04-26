using ekart.Models;

namespace ekart.Repositories
{
    
    public interface IUserRepository
    {
        void AddUser(UserProfile user);
        List<UserProfile> GetUsers();
        UserProfile? GetByEmail(string email);
    }
}