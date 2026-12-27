namespace FarahProject.Application.Dtos
{
    public class FavoriteRequestDto
    {
        public Guid ProductId { get; set; }
    }

    public class FavoriteResponseDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string NameOfProduct { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }
}
