// ============================================================
// UserService.cs - Business Logic for User operations
// This layer sits between the Controller and the Repository
// Controllers call Services, Services call Repositories
//
// Responsibilities:
// - Register a new user (with password hashing)
// - Login a user (validate email + password)
// - Get all users
// ============================================================

using ekart.Models;
using ekart.Repositories;
using ekart.DTOs;

namespace ekart.Services
{
    public class UserService : IUserService
    {
        // The repository handles all database operations for users
        private readonly IUserRepository _userRepository;

        // Constructor - ASP.NET injects IUserRepository automatically
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // -------------------------------------------------------
        // RegisterUser - Creates a new user account
        // Called by: UserController.Register()
        // -------------------------------------------------------
        public void RegisterUser(CreateUserRequest request)
        {
            // Step 1: Check if the email is already registered
            var existingUser = _userRepository.GetByEmail(request.Email);

            if (existingUser != null)
            {
                // Email already exists - throw an error
                // ExceptionMiddleware will catch this and return 400 Bad Request
                throw new ArgumentException("This email is already registered. Please use a different email.");
            }

            // Step 2: Hash the password before saving
            // We NEVER store plain text passwords in the database
            // BCrypt converts "mypassword123" into something like "$2a$11$xyz..."
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Step 3: Create the UserProfile object to save to the database
            var newUser = new UserProfile
            {
                UserName = request.UserName,
                Email = request.Email,
                LoginType = request.LoginType,  // "Customer" or "Seller"
                PasswordHash = hashedPassword    // Store the hashed password, not the plain one
            };

            // Step 4: Save the user to the database via the repository
            _userRepository.AddUser(newUser);
        }

        // -------------------------------------------------------
        // Login - Validates user credentials and returns the user
        // Called by: AuthController.Login()
        // -------------------------------------------------------
        public UserProfile? Login(string email, string password)
        {
            // Step 1: Find the user by email in the database
            var user = _userRepository.GetByEmail(email);

            if (user == null)
            {
                // No user found with this email
                // We throw UnauthorizedAccessException -> ExceptionMiddleware returns 401
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            // Step 2: Verify the password
            // BCrypt.Verify compares the plain text password with the stored hash
            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (isPasswordCorrect == false)
            {
                // Password does not match
                // We use the same error message to not reveal which field was wrong (security best practice)
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            // Step 3: Return the user object - the controller will use it to generate a JWT token
            return user;
        }

        // -------------------------------------------------------
        // GetUsers - Returns all registered users
        // Called by: UserController.GetUsers()
        // -------------------------------------------------------
        public List<UserProfile> GetUsers()
        {
            // Simply fetch all users from the database via the repository
            return _userRepository.GetUsers();
        }
    }
}
