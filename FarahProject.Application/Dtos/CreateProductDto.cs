using Microsoft.AspNetCore.Http;

namespace FarahProject.Application.Dtos
{
    public class CreateProductRequestDto
    {
        public string NameOfProduct { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public IFormFile ImageUrl { get; set; } = default!;
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
    }

    public class CreateProductResponseDto
    {
        public Guid Id { get; set; }
        public string NameOfProduct { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
    }
}
