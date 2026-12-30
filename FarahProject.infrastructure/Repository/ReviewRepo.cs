using FarahProject.Application.contracts.Repository;
using FarahProject.Application.Dtos;
using FarahProject.Domain.contract;
using FarahProject.infrastructure.Data.Entities;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Repository
{
    public class ReviewRepo : IReviewRepo
    {
        private readonly IUniteWork _uniteWork;
        public ReviewRepo(IUniteWork uniteWork)
        {
            _uniteWork = uniteWork;

        }
        public async Task<Result<ReviewResponseDto>> AddReviewAsync(string userId, ReviewRequestDto reviewRequestDto, CancellationToken token = default!)
        {
            if (string.IsNullOrWhiteSpace(reviewRequestDto.ReviewText))
            {
                return Result<ReviewResponseDto>.Failure(Error.BusinessRule("ErrorType.BadRequest", "Your Review is Empty"));
            }

            var newReview = new Review()
            {
                userID = userId,
                productID = reviewRequestDto.productId,
                ReviewText = reviewRequestDto.ReviewText
            };
             _uniteWork.GetRepository<Review>().InsertData(newReview);
            var result = await _uniteWork.SaveChangesAsync();
            if(result == 0)
            {
                return Result<ReviewResponseDto>.Failure(Error.Failure("ErrorType.Faluire", "Fauild To Add This Review"));
            }

            var reviewAdded = new ReviewResponseDto()
            {
                ReviewID = newReview.Id,
                ReviewText = newReview.ReviewText,
                productId = newReview.productID,
                userId = newReview.userID
            };
            return Result<ReviewResponseDto>.Success(reviewAdded);
        }

        public async Task<Result<ReviewResponseDto>> EditReviewAsync(
            string userId,
            Guid reviewId,
            EditReviewRequestDto request,
            CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(request.ReviewText))
            {
                return Result<ReviewResponseDto>.Failure(
                    Error.BusinessRule("ErrorType.BadRequest", "Your Review is Empty"));
            }

            var repository = _uniteWork.GetRepository<Review>();
            var review = await repository.GetByIdAsync(reviewId, token);
            if (review is null )
            {
                return Result<ReviewResponseDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Review not found."));
            }

            if (review.userID != userId)
            {
                return Result<ReviewResponseDto>.Failure(
                    Error.Forbidden("ErrorType.Forbidden", "You cannot edit another user's review."));
            }

            review.ReviewText = request.ReviewText;
            repository.UpdateData(review, token);

            var result = await _uniteWork.SaveChangesAsync(token);
            if (result == 0)
            {
                return Result<ReviewResponseDto>.Failure(
                    Error.Failure("ErrorType.Failure", "Failed to update this review."));
            }

            var editedReview = new ReviewResponseDto
            {
                ReviewID = review.Id,
                ReviewText = review.ReviewText,
                productId = review.productID,
                userId = review.userID
            };

            return Result<ReviewResponseDto>.Success(editedReview);
        }

        public async Task<Result<ReviewResponseDto>> GetReviewByIdAsync(Guid reviewId, CancellationToken token = default)
        {
            var repository = _uniteWork.GetRepository<Review>();
            var review = await repository.GetByIdAsync(reviewId, token);
            if (review is null)
            {
                return Result<ReviewResponseDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Review not found."));
            }

            var reviewResponse = new ReviewResponseDto
            {
                ReviewID = review.Id,
                ReviewText = review.ReviewText,
                productId = review.productID,
                userId = review.userID
            };

            return Result<ReviewResponseDto>.Success(reviewResponse);
        }
    }
}
