using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace demo.Controllers
{ 
[ApiController]
[Route("api/[controller]")] // api/Auth/Login
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("login")]
    [AllowAnonymous] // Must be anonymous so unauthenticated users can get a token
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // 1. Validate user credentials against your database (mocked here for example)
        if (request.Username != "mugdha" && request.Password != "mugdha@123")
        {
            return Unauthorized(new { Error = "Invalid username or password." });
        }

        // 2. Define the payload claims. This is used by tokens second part : 'payload' part
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, "mugdha"),
            new Claim(JwtRegisteredClaimNames.Email, "mugdha@gmail.com"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            
            // Custom details to be added in payload and later checked
            new Claim("status", "active"),
            new Claim("department", "Finance"),// imagine these values coming from database agianst user 'mugdha'
            new Claim("role", "Manager")
        };

        // 3. Use the EXACT same secret key configured in Program.cs
        // - this is used for third part of JWT token - 'secret key' which is used for encryption
        var secretKey = _configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatIsAtLeast32CharsLong!";
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var securityKey = new SymmetricSecurityKey(keyBytes);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // 4. Create the token descriptor (matches ValidateLifetime = true)
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            
            Expires = DateTime.UtcNow.AddHours(2), // after 2 hours this token is invalid
            SigningCredentials = credentials
            // Note: If you enable ValidateIssuer / ValidateAudience in Program.cs,
            // also set Issuer = "..." and Audience = "..." here.
        };

        // 5. Serialize the token into a JWT string
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor); // we have created token here
        var jwtString = tokenHandler.WriteToken(token); // converted token into string format

        return Ok(new
        {
            AccessToken = jwtString,
            ExpiresInSeconds = 7200
        }); // sent as reply
    }
}
}
public record LoginRequest(string Username, string Password);


