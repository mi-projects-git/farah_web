namespace FarahProject.Application.Dtos
{
    public class ProductWithReviewsDto
    {
        public Guid Id { get; set; }
        public string NameOfProduct { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CountOfSell { get; set; }
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
        public IReadOnlyList<ProductReviewDto> Reviews { get; set; } = Array.Empty<ProductReviewDto>();
    }

    public class ProductReviewDto
    {
        public Guid ReviewId { get; set; }
        public Guid ProductId { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string ReviewerDisplayName { get; set; } = string.Empty;
        public string? ReviewerImageUrl { get; set; }
    }
}
