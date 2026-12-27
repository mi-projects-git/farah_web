using AcadmyCourses.IDentity.Api.Controllers;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FarahProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FavoriteController : BaseApiController
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFavorites(CancellationToken cancellationToken)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _favoriteService.GetFavoritesAsync(userId, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddFavorite(
            [FromBody] FavoriteRequestDto request,
            CancellationToken cancellationToken)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _favoriteService.AddFavoriteAsync(userId, request, cancellationToken);
            return HandleResult(result);
        }

        [HttpPut("{favoriteId:guid}")]
        public async Task<IActionResult> UpdateFavorite(
            Guid favoriteId,
            [FromBody] FavoriteRequestDto request,
            CancellationToken cancellationToken)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _favoriteService.UpdateFavoriteAsync(
                userId, favoriteId, request, cancellationToken);
            return HandleResult(result);
        }

        [HttpDelete("{favoriteId:guid}")]
        public async Task<IActionResult> DeleteFavorite(
            Guid favoriteId,
            CancellationToken cancellationToken)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _favoriteService.DeleteFavoriteAsync(
                userId, favoriteId, cancellationToken);
            return HandleResult(result);
        }
    }
}
