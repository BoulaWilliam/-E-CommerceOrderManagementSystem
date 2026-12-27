using E_CommerceOrderManagement.Core.Auth;
using System;
using System.Collections.Generic;

namespace E_CommerceOrderManagement.Core.Entities
{
    public class Customer : BaseEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        // Relationships

        // One Customer has many Orders.
        public ICollection<Order> Orders { get; private set; }
            = new HashSet<Order>();

        // One Customer can be linked to one AppUser.
        // Nullable because a Customer may exist without a login account.
        public int? AppUserId { get; private set; }
        public AppUser? AppUser { get; private set; }

        private Customer() { }

        public Customer(string fullName, string email, string phoneNumber)
        {
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string fullName, string phoneNumber)
        {
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        // Links this Customer to an AppUser account.
        public void LinkToAppUser(int appUserId)
        {
            if (appUserId <= 0)
                throw new ArgumentException("Invalid AppUser ID.");

            if (AppUserId.HasValue)
                throw new InvalidOperationException(
                    "Customer is already linked to a user.");

            AppUserId = appUserId;
        }
    }
}