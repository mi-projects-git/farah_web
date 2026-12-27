namespace FarahProject.infrastructure.Data.Entities
{
    public class Favorite
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public Guid ProductId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public FarahProject.Domain.Entity.Product Product { get; set; } = null!;
    }
}
