using AcadmyCourses.IDentity.Api.Controllers;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FarahProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : BaseApiController
    {
        private readonly IReviewService _reviewService;
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }


        [HttpPost("AddReview-Review")]
        [Authorize]

        public async Task<IActionResult> AddReview(
            [FromBody] ReviewRequestDto reviewRequestDto,
            CancellationToken cancellationToken)
        {
            var userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userID))
            {
                return Unauthorized();
            }

            var newReview = await _reviewService.AddReviewAsync(userID, reviewRequestDto, cancellationToken);
            return HandleResult(newReview);
        }

        [HttpPut("{reviewId:guid}")]
        [Authorize]
        public async Task<IActionResult> EditReview(
            Guid reviewId,
            [FromBody] EditReviewRequestDto request,
            CancellationToken cancellationToken)
        {
            var userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userID))
            {
                return Unauthorized();
            }

            var result = await _reviewService.EditReviewAsync(userID, reviewId, request, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("GetByID")]
        public async Task<IActionResult> GetReviewById(
         [FromQuery]   Guid reviewId,
            CancellationToken cancellationToken)
        {
            var result = await _reviewService.GetReviewByIdAsync(reviewId, cancellationToken);
            return HandleResult(result);
        }
    }
}
