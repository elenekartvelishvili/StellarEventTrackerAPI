using StellarEventTrackerAPI.Models;
using StellarEventTrackerAPI.DTOs;
using Microsoft.AspNetCore.Identity;
using StellarEventTrackerAPI.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace StellarEventTrackerAPI.Services
{
    public class AuthService
    {
        private readonly GalaxyDbContext _context;
        private readonly IConfiguration _configuration;
        public AuthService(GalaxyDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public void RegisterUser(RegisterDTO dto)
        {
            var hasher = new PasswordHasher<User>();
            var user = new User
            {
                Username = dto.Username

            };
            user.PasswordHash = hasher.HashPassword(user, dto.Password);
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public string? LoginUser(LoginDTO dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Username == dto.Username);

            if (user == null)
                return null;

            var hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.password
            );

            if (result != PasswordVerificationResult.Success)
                return null;

           
            var claims = new[]
            {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }
} 

    


