
using E_CommerceOrderManagement.Core.Auth;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Repository.Interfaces;
using E_CommerceOrderManagement.Service.DTOs.Auth;
using E_CommerceOrderManagement.Service.Interfaces;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceOrderManagement.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<AppUser> _passwordHasher;

        public AuthService(
            IUnitOfWork unitOfWork,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<AppUser>();
        }

        // ========================================
        // Register a new Customer account
        // ========================================

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            // Check whether an AppUser already uses this email.
            var users = await _unitOfWork.AppUsers.GetAllAsync();

            if (users.Any(u => u.Email == normalizedEmail))
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            // Check whether a Customer record already exists.
            var customers = await _unitOfWork.Customers.GetAllAsync();

            var customer = customers.FirstOrDefault(
                c => c.Email.Equals(
                    normalizedEmail,
                    StringComparison.OrdinalIgnoreCase));

            if (customer?.AppUserId.HasValue == true)
            {
                throw new InvalidOperationException(
                    "This customer already has an account.");
            }

            // ========================================
            // Create AppUser
            // ========================================

            var appUser = new AppUser(normalizedEmail, "TEMP");

            var passwordHash = _passwordHasher.HashPassword(
                appUser,
                dto.Password);

            appUser.UpdatePassword(passwordHash);

            // New accounts always receive Customer role.
            await _unitOfWork.AppUsers.AddAsync(appUser);

            await _unitOfWork.CompleteAsync();

            // ========================================
            // Create or Link Customer
            // ========================================

            if (customer == null)
            {
                customer = new Customer(
                    dto.FullName,
                    normalizedEmail,
                    dto.PhoneNumber);

                await _unitOfWork.Customers.AddAsync(customer);
            }

            // Link Customer to AppUser.
            customer.LinkToAppUser(appUser.Id);

            // Do NOT call Update(customer).
            // EF Core already tracks the entity.
            // A new Customer is tracked as Added.
            // An existing Customer is tracked as Modified
            // automatically when AppUserId changes.

            await _unitOfWork.CompleteAsync();

            // ========================================
            // Generate JWT
            // ========================================

            return GenerateJwtToken(appUser);
        }

        // ========================================
        // Login
        // ========================================

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            var users = await _unitOfWork.AppUsers.GetAllAsync();

            var appUser = users.FirstOrDefault(
                u => u.Email == normalizedEmail);

            if (appUser == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            if (!appUser.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "This account is deactivated.");
            }

            // Verify password.
            var verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    appUser,
                    appUser.PasswordHash,
                    dto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            return GenerateJwtToken(appUser);
        }

        // ========================================
        // Generate JWT Token
        // ========================================

        private AuthResponseDto GenerateJwtToken(AppUser appUser)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            var secretKey = jwtSettings["Key"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            if (string.IsNullOrWhiteSpace(secretKey) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT configuration is missing.");
            }

            if (Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT Secret Key must be at least 32 bytes long.");
            }

            var expirationMinutes = int.TryParse(
                jwtSettings["DurationInMinutes"],
                out var minutes)
                ? minutes
                : 60;

            var expiresAt = DateTime.UtcNow.AddMinutes(
                expirationMinutes);

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    appUser.Id.ToString()),

                new Claim(
                    ClaimTypes.Email,
                    appUser.Email),

                new Claim(
                    ClaimTypes.Role,
                    appUser.Role.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return new AuthResponseDto
            {
                UserId = appUser.Id,
                Email = appUser.Email,
                Role = appUser.Role,
                Token = tokenString,
                ExpiresAt = expiresAt
            };
        }
    }
}
