using E_CommerceOrderManagement.Core.Entities;
using System;

namespace E_CommerceOrderManagement.Core.Auth
{
    public class AppUser : BaseEntity
    {
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRoleEnum Role { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Relationship

        // One AppUser can be linked to one Customer.
        // Nullable because Admin accounts do not require a Customer.
        public Customer? Customer { get; private set; }

        private AppUser() { }

        public AppUser(string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.");

            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
            Role = UserRoleEnum.Customer;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdatePassword(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.");

            PasswordHash = passwordHash;
        }

        public void ChangeRole(UserRoleEnum role)
        {
            if (!Enum.IsDefined(typeof(UserRoleEnum), role))
                throw new ArgumentException("Invalid user role.");

            Role = role;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}