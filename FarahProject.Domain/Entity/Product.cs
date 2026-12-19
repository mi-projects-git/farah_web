using FarahProject.infrastructure.Configutations;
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
        public decimal Rating { get; set; } = default!;
        public int Quantity { get; set; }
        public DateTime CreateAt { get; set; }
        public bool IsAvailable { get; set; }
        public Category Category { get; set; } =default!;
        public int CategoryId { get; set; }
        
    }
}
