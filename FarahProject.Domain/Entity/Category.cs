using FarahProject.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Configutations
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime  CreateAt { get; set; }
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
        public Guid ProductId { get; set; }

    }
}
