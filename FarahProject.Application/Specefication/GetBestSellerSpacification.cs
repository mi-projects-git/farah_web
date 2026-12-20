using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;

namespace FarahProject.Application.Specefication
{
    public class GetBestSellerSpacification : BaseSpecification<Product>
    {
        public GetBestSellerSpacification(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be positive.");
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be positive.");
            }

            var skip = checked((pageNumber - 1) * pageSize);
            AddOrderByDescending(product => product.CountOfSell);
            ApplyPaging(skip, pageSize);
        }
    }
}
