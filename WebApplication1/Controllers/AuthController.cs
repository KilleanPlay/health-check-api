using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly string jwtKey = "cokGizliBirAnahtar123!"; // Program.cs'deki key ile ayný olmalý

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Örnek kullanýcý kontrolü (gerçek projede veritabanýndan gelir)
            if (request.Username == "admin" && request.Password == "1234")
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(jwtKey);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, request.Username)
                    }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new { token = tokenString });
            }

            return Unauthorized(new { message = "Hatalý kullanýcý adý veya þifre." });
        }

        [HttpGet("secure")]
        [Authorize]
        public IActionResult Secure()
        {
            return Ok($"Merhaba {User.Identity?.Name}, bu korumalý bir endpoint!");
        }
    }

    // Giriþ isteði için model
  public class LoginRequest
  {
      public string Username { get; set; }
      public string Password { get; set; }
  }
} 
