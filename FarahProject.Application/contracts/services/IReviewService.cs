using FarahProject.Application.Dtos;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.contracts.services
{
    public interface IReviewService
    {
        public Task<Result<ReviewResponseDto>> AddReviewAsync(string userId, ReviewRequestDto reviewRequestDto, CancellationToken token = default);
        public Task<Result<ReviewResponseDto>> EditReviewAsync(string userId, Guid reviewId, EditReviewRequestDto request, CancellationToken token = default);
        public Task<Result<ReviewResponseDto>> GetReviewByIdAsync(Guid reviewId, CancellationToken token = default);
    }
}
