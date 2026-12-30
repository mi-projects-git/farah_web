using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Domain.Entity
{
    public class Cart
    {
        public string UserId { get; set; } = string.Empty;

        public List<CartItem> Items { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public decimal TotalPrice =>
            Items.Sum(x => x.TotalPrice);

        public int TotalQuantity =>
            Items.Sum(x => x.Quantity);
    }
}
