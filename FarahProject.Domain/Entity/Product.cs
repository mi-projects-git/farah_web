using FarahProject.infrastructure.Configutations;
using FarahProject.infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Domain.Entity
{
    public class Product
    {
        public Guid Id { get; set; }
        public string NameOfProduct { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CountOfSell { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public int Quantity { get; set; }
        public DateTime CreateAt { get; set; }
        public bool IsAvailable { get; set; }
        public Category Category { get; set; } = default!;
        public int CategoryId { get; set; }
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
    }
}
