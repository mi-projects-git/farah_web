namespace FarahProject.Application.Dtos
{
    public class BestSellerProductDto
    {
        public Guid Id { get; set; }
        public string NameOfProduct { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CountOfSell { get; set; }
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
    }

    public class PagedBestSellerProductsResponseDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int ItemsCount { get; set; }
        
        public int TotalPages { get; set; }
        public IReadOnlyList<BestSellerProductDto> Items { get; set; } = Array.Empty<BestSellerProductDto>();
    }
}
