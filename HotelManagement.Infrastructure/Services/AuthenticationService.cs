using HotelManagement.Application.Features.Auth.DTOs;
using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Application.Interfaces.Services;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(IAuthRepository authRepository, IConfiguration configuration, ILogger<AuthenticationService> logger)
        {
            _authRepository = authRepository;
            _config = configuration;
            _logger = logger;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var existingStaff = await _authRepository.GetByEmailAsync(dto.Email);
            if (existingStaff != null)
            {
                _logger.LogInformation("User already exists.");
                return false;
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var newStaff = new Staff
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Role = StaffRole.Housekeeping,
                PasswordHash = hashedPassword
            };

            var result = await _authRepository.AddAsync(newStaff);
            return result > 0;
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var staff = await _authRepository.GetByEmailAsync(dto.Email);

            if (staff == null || !BCrypt.Net.BCrypt.Verify(dto.Password, staff.PasswordHash))
            {
                _logger.LogInformation("Invalid email or password.");
                return string.Empty;
            }

            return GenerateJwtTokenAsync(staff.Id, staff.Email, staff.Role);
        }

        public async Task<Staff?> GetCurrentStaff(int staffId)
        {
            var staff = await _authRepository.GetByIdAsync(staffId);

            if (staff == null)
            {
                _logger.LogInformation("Staff does not exist.");
                return null;
            }

            return staff;
        }

        public string GenerateJwtTokenAsync(int id, string email, StaffRole role)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var secretKey = jwtSettings["SecretKey"] ?? "";
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expirationHours = int.Parse(jwtSettings["ExpirationInHours"]);

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, role.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
                }),
                Expires = DateTime.UtcNow.AddHours(expirationHours),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            _logger.LogInformation("JWT token generated for user: {Email}", email);

            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> ValidateUserAsync(string email, string password)
        {
            // In a real application, you would validate against a database
            // This is a simplified example
            await Task.Delay(100); // Simulate async operation

            // Sample users for demonstration
            var validUsers = new Dictionary<string, (string Password, string Role)>
            {
                { "admin@hotel.com", ("admin123", "Admin") },
                { "manager@hotel.com", ("manager123", "Manager") },
                { "staff@hotel.com", ("staff123", "Staff") }
            };

            if (validUsers.TryGetValue(email, out var user))
            {
                return user.Password == password;
            }

            return false;
        }

    }
}
