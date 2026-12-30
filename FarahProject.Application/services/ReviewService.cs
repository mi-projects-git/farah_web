using FarahProject.Application.contracts.Repository;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepo _reviewRepo;
        public ReviewService(IReviewRepo reviewRepo)
        {
            _reviewRepo = reviewRepo;

        }

        public async Task<Result<ReviewResponseDto>> AddReviewAsync(string userId, ReviewRequestDto reviewRequestDto, CancellationToken token = default)
        {
            return await _reviewRepo.AddReviewAsync(userId, reviewRequestDto, token);
        }

        public async Task<Result<ReviewResponseDto>> EditReviewAsync(string userId, Guid reviewId, EditReviewRequestDto request, CancellationToken token = default)
        {
            return await _reviewRepo.EditReviewAsync(userId, reviewId, request, token);
        }

        public async Task<Result<ReviewResponseDto>> GetReviewByIdAsync(Guid reviewId, CancellationToken token = default)
        {
            return await _reviewRepo.GetReviewByIdAsync(reviewId, token);
        }
    }
}

