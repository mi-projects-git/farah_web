using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Domain.Entity
{
    public class Rate
    {
        public Guid Id { get; set; }

        [RangeAttribute(1, 5)]
        public double Stars { get; set; }
        public DateTime CreatAt { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; } =default!;
    }
}
