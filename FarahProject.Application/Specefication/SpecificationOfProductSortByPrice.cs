using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;


namespace FarahProject.Application.Specefication
{
    public class SpecificationOfProductSortByPrice : BaseSpecification<Product>
    {


        public SpecificationOfProductSortByPrice()
        {
            AddOrderByDescending(p => p.Price);
        }
    }
}
