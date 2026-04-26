// ============================================================
// JwtTokenService.cs - Generates JWT Tokens after login
//
// What is a JWT Token?
// - JWT = JSON Web Token
// - It is a string that looks like: xxxxx.yyyyy.zzzzz
// - It contains 3 parts: Header, Payload (Claims), Signature
// - The server generates it after login and sends it to the client
// - The client sends it back in every request as: Authorization: Bearer <token>
// - The server validates the token to know WHO is making the request
//
// What are Claims?
// - Claims are pieces of information stored inside the token
// - Example: the user's name, email, and role
// - When the token arrives, we can read these claims to know who the user is
// ============================================================

using ekart.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ekart.Security
{
    public class JwtTokenService
    {
        // IConfiguration lets us read values from appsettings.json
        private readonly IConfiguration _configuration;

        // Constructor - ASP.NET injects IConfiguration automatically
        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // -------------------------------------------------------
        // GenerateToken - Creates a JWT token for the logged-in user
        // Called by: AuthController.Login()
        // -------------------------------------------------------
        public string GenerateToken(UserProfile user)
        {
            // Step 1: Define the Claims (information to store inside the token)
            // These claims can be read later from any controller using User.FindFirstValue()
            var claims = new[]
            {
                new Claim("userId", user.Id.ToString()),         // Store the userId so controllers can read it from the token
                new Claim(ClaimTypes.Name, user.UserName),      // Store the username
                new Claim(ClaimTypes.Email, user.Email),        // Store the email
                new Claim(ClaimTypes.Role, user.LoginType)      // Store the role: Customer / Seller / Admin
            };

            // Step 2: Create the signing key from our secret key in appsettings.json
            // This key is used to sign the token so no one can tamper with it
            string secretKeyString = _configuration.GetValue<string>("JwtSettings:SecretKey")!;
            var secretKeyBytes = Encoding.UTF8.GetBytes(secretKeyString);
            var signingKey = new SymmetricSecurityKey(secretKeyBytes);

            // Step 3: Create the signing credentials using HMAC SHA256 algorithm
            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            // Step 4: Read expiry time from appsettings.json (e.g. 60 minutes)
            int expiryMinutes = _configuration.GetValue<int>("JwtSettings:ExpiryMinutes");

            // Step 5: Build the JWT token with all the settings
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],       // Who issued the token (our app)
                audience: _configuration["JwtSettings:Audience"],   // Who the token is for (our users)
                claims: claims,                                      // The user info stored in the token
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes), // When the token expires
                signingCredentials: signingCredentials               // The signature to prevent tampering
            );

            // Step 6: Convert the token object to a string and return it
            // This is the string that gets sent to the client
            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;
        }
    }
}
