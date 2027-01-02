using ECommerceAPI.Configuration;
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerceAPI.Services
{
    public class AuthService
    {
        /*  ياخد RegisterDto
        يعمل Hash للباسورد
        يخزنUser في DB  */

        private readonly AppDbContext _context;
        private readonly JwtOptions _jwt;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(AppDbContext context, IOptions<JwtOptions> jwt)
        {
            _context = context;
            _jwt = jwt.Value;
        }

        public bool Register(RegisterDto dto)
        {
            // لو الإيميل موجود  قبل كدا
            if (_context.Users.Any(u => u.Email == dto.Email))
                return false;

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Role = ECommerceAPI.enums.UserRoleClass.UserRole.Customer
            };

            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            try
            {
                _context.SaveChanges();
            }
            // Two requests can both pass the check above, so the unique index has the final word.
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return false;
            }

            return true;
        }

        public string? Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);
            if (user == null)
            {
                return null;
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return GenerateToken(user);
        }

        private string GenerateToken(User user)
        {
            var credentials = new SigningCredentials(_jwt.CreateSigningKey(), SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name,           user.Username),
                new Claim(ClaimTypes.Email,          user.Email),
                new Claim(ClaimTypes.Role,           user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
