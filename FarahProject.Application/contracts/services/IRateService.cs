using FarahProject.Application.Dtos;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.contracts.services
{
    public interface IRateService
    {
        Task<Result<bool>> AddNewReview(AddRateDto data, CancellationToken token = default);
    }
}
