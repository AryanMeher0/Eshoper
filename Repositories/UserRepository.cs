using ekart.Data;
using ekart.Models;

namespace ekart.Repositories
{   
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }   
        
        public void AddUser(UserProfile user)
        {
            Console.WriteLine(">>> AddUser called <<<");

            _context.Users.Add(user);

            int rows = _context.SaveChanges();
            Console.WriteLine($">>> Rows affected: {rows} <<<");
        }

        
        // public void AddUser(UserProfile user)
        // {
        //     _context.Add(user);
        //     _context.SaveChanges();
        // }

        public List<UserProfile> GetUsers()
        {
            return _context.Users.ToList();
        }

        public UserProfile? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }
    }
}