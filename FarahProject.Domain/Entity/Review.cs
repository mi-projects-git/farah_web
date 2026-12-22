using FarahProject.infrastructure.Data.Entities;

namespace FarahProject.infrastructure.Data.Entities
{
    public class Review
    {
        public Guid Id { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public Guid productID { get; set; }
        public string userID { get; set; } = string.Empty;
        public FarahProject.Domain.Entity.Product product { get; set; } = null!;
        public ApplicationUser user { get; set; } = null!;
    }
}
