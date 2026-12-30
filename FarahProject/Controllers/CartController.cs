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
    [Authorize]
    public class CartController : BaseApiController
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        #region Get Cart

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _cartService.GetCartAsync(userId);

            return HandleResult(result);
        }

        #endregion

        #region Add Item

        [HttpPost("items")]
        public async Task<IActionResult> AddItem(
            [FromBody] AddCartItemDto request)
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _cartService.AddItemAsync(
                userId, request);

            return HandleResult(result);
        }

        #endregion

        #region Update Quantity

        [HttpPut("items/{productId:guid}")]
        public async Task<IActionResult> UpdateQuantity(
            Guid productId,
            [FromBody] UpdateQuantityDto request)
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _cartService.UpdateQuantityAsync(
                userId,
                productId,
                request.Quantity);

            return HandleResult(result);
        }

        #endregion

        #region Remove Item

        [HttpDelete("items/{productId:guid}")]
        public async Task<IActionResult> RemoveItem(Guid productId)
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _cartService.RemoveItemAsync(
                userId, productId);

            return HandleResult(result);
        }

        #endregion

        #region Clear Cart

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _cartService.ClearCartAsync(userId);

            return HandleResult(result);
        }

        #endregion
    }
}
