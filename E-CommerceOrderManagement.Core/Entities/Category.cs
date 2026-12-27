using System;
using System.Collections.Generic;
using System.Text;

namespace E_CommerceOrderManagement.Core.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }


        //Relationship
        //One Category has many Products.
        public ICollection<Product> Products { get; private set; }= new HashSet<Product>();

        private Category() {}

        public Category(string name, string? description)
        {
            Name = name;
            Description = description;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
        public void Update(string name, string? description)
        {
            Name = name;
            Description = description;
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
