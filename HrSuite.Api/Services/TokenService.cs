using Application.Abstraction;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HrSuite.Api.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly UserManager<AppUser> _userManager;

        public TokenService(IConfiguration config, UserManager<AppUser> userManager)
        {
            _config = config;
            _userManager = userManager;
        }

        public async Task<string> CreateToken(AppUser user, string role = null)
        {
            var roleClaims = await GetUserRoles(user);

            var claims = new List<Claim>
            {
                new Claim("id", user.Id),
                new Claim("email" , user.Email ?? ""),
                new Claim(ClaimTypes.Role, roleClaims),
                new Claim("profileId", user?.Profile?.Id.ToString()),
                new Claim("position", user.Profile.Position),
                new Claim("displayName", $"{user.Profile.FirstName} {user.Profile.LastName}")

            };


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:TokenKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddYears(10),
                Issuer = "",
                Audience = "",
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        private async Task<string> GetUserRoles(AppUser user)
        {
            var roleClaims = await _userManager.GetRolesAsync(user);
            return roleClaims.FirstOrDefault() ?? string.Empty;
        }
    }
}
