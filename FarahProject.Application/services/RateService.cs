using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using StockManagment.Application.common;

namespace FarahProject.Application.services
{
    public class RateService : IRateService
    {
        private readonly IUniteWork _uniteWork;
        public RateService(IUniteWork uniteWork)
        {
            _uniteWork = uniteWork;

        }
        public async Task<Result<bool>> AddNewReview(AddRateDto data, CancellationToken token = default)
        {

            if(data.Rate<1|| data.Rate > 5)
            {
                return Result<bool>.Failure(Error.Failure("ErrorType.Failure", "Rate Must Be Between 1 and 5"));
            }

            var rate = new Rate()

            {
                Stars = data.Rate,
                ProductId = data.ProductId
            };
            _uniteWork.GetRepository<Rate>().InsertData(rate);
            var result = await _uniteWork.SaveChangesAsync();
            if (result == 0)
            {
                return Result<bool>.Failure(Error.Failure("ErrorType.Failure", "Rate not Add"));
            }
            return Result<bool>.Success(true);
        }
    }
}
