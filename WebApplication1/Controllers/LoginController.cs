using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebApplication1.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class LoginController : ControllerBase
	{
		[HttpPost]
		public IActionResult Login([FromBody] LoginRequest request)
		{
			// Þu an için sabit kullanýcý adý ve þifre kontrolü
			if (request.Username != "admin" || request.Password != "1234")
				return Unauthorized("Geçersiz kullanýcý adý veya þifre");

			var tokenHandler = new JwtSecurityTokenHandler();
			var key = Encoding.UTF8.GetBytes("cokGizliBirAnahtar123!"); // Program.cs ile ayný key olmalý

			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(new[]
				{
					new Claim(ClaimTypes.Name, request.Username)
				}),
				Expires = DateTime.UtcNow.AddHours(1),
				SigningCredentials = new SigningCredentials(
					new SymmetricSecurityKey(key),
					SecurityAlgorithms.HmacSha256Signature
				)
			};

			var token = tokenHandler.CreateToken(tokenDescriptor);
			var jwt = tokenHandler.WriteToken(token);

			return Ok(new { token = jwt });
		}
	}

/*	public class LoginRequest
	{
		public string Username { get; set; }
		public string Password { get; set; }
	}*/
} 
