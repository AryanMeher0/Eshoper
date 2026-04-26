// ============================================================
// UserController.cs - Handles User Registration and Listing
// Route: /api/users
//
// Who can access:
// - Register: Anyone (Guest) - no token needed
// - GetUsers:  Anyone - no token needed (can restrict later)
//
// Flow for Register:
// 1. Guest sends name, email, password, and role (Customer or Seller)
// 2. We validate the input
// 3. We save the user to the database with a hashed password
// ============================================================

using Microsoft.AspNetCore.Mvc;
using ekart.Services;
using ekart.DTOs;
using ekart.Validators;

namespace ekart.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        // IUserService handles all user-related business logic
        private readonly IUserService _userService;

        // Constructor - ASP.NET injects IUserService automatically
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // POST /api/users/register
        // This endpoint is PUBLIC - no token required
        // A guest can register as a Customer or Seller
        [HttpPost("register")]
        public IActionResult Register(CreateUserRequest request)
        {
            // Step 1: Validate the request using our custom validator
            // This checks things like: is the email valid? is the username empty?
            var errors = CreateUserRequestValidator.Validate(request);

            // Step 2: If there are any validation errors, return 400 Bad Request
            if (errors.Any())
            {
                return BadRequest(new { Errors = errors });
            }

            // Step 3: Call the service to register the user
            // The service will hash the password and save to the database
            // If the email is already taken, the service throws ArgumentException
            // which is caught by ExceptionMiddleware and returns 400
            _userService.RegisterUser(request);

            // Step 4: Return success message
            return Ok(new { message = "User registered successfully" });
        }

        // GET /api/users
        // Returns all registered users
        // This is PUBLIC for now - can add [Authorize(Roles = "Admin")] to restrict
        [HttpGet]
        public IActionResult GetUsers()
        {
            // Call the service to get all users from the database
            var users = _userService.GetUsers();

            // Return the list of users with 200 OK
            return Ok(users);
        }
    }
}
