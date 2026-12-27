using E_CommerceOrderManagement.Core.Auth;
using Microsoft.AspNetCore.Identity;

namespace E_CommerceOrderManagement.APIs.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var unitOfWork = scope.ServiceProvider
                .GetRequiredService<IUnitOfWork>();

            var configuration = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            var email = configuration["InitialAdmin:Email"];
            var password = configuration["InitialAdmin:Password"];

            // Skip seeding if credentials are not configured.
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            email = email.Trim().ToLowerInvariant();

            if (password.Length < 8)
                throw new InvalidOperationException(
                    "Initial Admin password must contain at least 8 characters.");

            var users = await unitOfWork.AppUsers.GetAllAsync();

            // Do not create another Admin if one already exists.
            if (users.Any(u => u.Role == UserRoleEnum.Admin))
                return;

            // Never promote an existing Customer account automatically.
            if (users.Any(u => u.Email == email))
                throw new InvalidOperationException(
                    "The configured Admin email already belongs to another account.");

            // Create Admin account.
            var admin = new AppUser(email, "TEMP");

            var passwordHasher = new PasswordHasher<AppUser>();

            var passwordHash = passwordHasher.HashPassword(
                admin,
                password);

            admin.UpdatePassword(passwordHash);
            admin.ChangeRole(UserRoleEnum.Admin);

            await unitOfWork.AppUsers.AddAsync(admin);
            await unitOfWork.CompleteAsync();
        }
    }
}