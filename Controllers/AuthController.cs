// ============================================================
// AuthController.cs - Handles Login
// Route: POST /api/auth/login
//
// Flow:
// 1. User sends email + password
// 2. We check the database to find the user
// 3. We verify the password using BCrypt
// 4. If valid, we generate a JWT token and return it
// 5. The user uses this token for all future protected requests
// ============================================================

using Microsoft.AspNetCore.Mvc;
using ekart.Security;
using ekart.Services;
using ekart.DTOs;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // JwtTokenService generates the JWT token after successful login
    private readonly JwtTokenService _jwtService;

    // IUserService handles the business logic for finding and validating the user
    private readonly IUserService _userService;

    // Constructor - ASP.NET automatically injects these services (Dependency Injection)
    public AuthController(JwtTokenService jwtService, IUserService userService)
    {
        _jwtService = jwtService;
        _userService = userService;
    }

    // POST /api/auth/login
    // Anyone can call this - no [Authorize] needed
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        // Step 1: Call the UserService to validate email and password
        // If the email does not exist or password is wrong, it throws UnauthorizedAccessException
        // That exception is caught by our ExceptionMiddleware and returns 401
        var user = _userService.Login(request.Email, request.Password);

        // user is guaranteed non-null here — Login() throws UnauthorizedAccessException
        // before returning null, so the null-forgiving operator (!) is safe to use
        var token = _jwtService.GenerateToken(user!);

        // Step 3: Return the token to the client
        // The client must send this token in the Authorization header for protected endpoints
        return Ok(new { token = token });
    }
}
