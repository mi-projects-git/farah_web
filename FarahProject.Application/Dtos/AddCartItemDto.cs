
using System.ComponentModel.DataAnnotations;
namespace FarahProject.Application.Dtos
{
   

    public class AddCartItemDto
    {
        public Guid ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}
