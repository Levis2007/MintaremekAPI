using Argon2Sharp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MintaremekAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MintaremekAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly FlottaContext _context;
        private readonly IConfiguration _configuration;
        public LoginController(FlottaContext context, IConfiguration configuration) 
        {
            _context = context;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost]

        public async Task<IActionResult> Login([FromBody] LoginDTO request) 
        {
            if (string.IsNullOrWhiteSpace(request.LoginName) || string.IsNullOrWhiteSpace(request.Password)) 
            {
                return BadRequest("A felhasználónév és a jelszó megadása kötelező.");
            }

            try
            {
                var user = await _context.Users
                     .AsNoTracking()
                     .FirstOrDefaultAsync(u => u.LoginName == request.LoginName);

                if (user == null || !VerifyPassword(request.Password, user.Hash))
                {
                    return Unauthorized("Hibás felhasználónév vagy jelszó.");
                }
                if (!string.Equals(user.Status, "active", StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(StatusCodes.Status403Forbidden, $"A fiók jelenlegi státusza ({user.Status}) nem engedélyezi a bejelentkezést.");
                }

                var roles = await _context.Userroles
                    .Where(ur => ur.UserId == user.Id)
                    .Join(_context.Roles,
                        ur => ur.RoleId,
                        r => r.Id,
                        (ur, r) => r.Megnevezes)
                    .ToListAsync();

                var token = GenerateJwtToken(user, roles);

                return Ok(new
                {
                    token,
                    userId = user.Id,
                    loginName = user.LoginName,
                    name = user.Name,
                    permission = user.Permission,
                    roles
                });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Szerverhiba történt a bejelentkezés során.");
            }
        }

        private string GenerateJwtToken(User user, List<string> roles) 
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.LoginName),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("permission", user.Permission.ToString()),
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));              
            }

            var expireMinutes = double.TryParse(jwtSettings["ExpireMinutes"], out var mins) ? mins : 60;

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static bool VerifyPassword(string plainPassword, string storedHash) 
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            try
            {
                return Argon2PhcFormat.VerifyPhcString(plainPassword, storedHash).IsValid;
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
}
