using FarahProject.Application.contracts.Repository;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(
            ICartRepository cartRepository,
            IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public Task<Result<Cart>> GetCartAsync(string userId)
        {
            return _cartRepository.GetAsync(userId);
        }
        public async Task<Result<Cart>> AddItemAsync(
            string userId,
            AddCartItemDto dto)
        {
            if (dto.ProductId == Guid.Empty)
            {
                return Result<Cart>.Failure(
                    Error.Validation("Cart.InvalidProductId", "A valid product ID is required."));
            }

            // 1. Validate Quantity
            if (dto.Quantity <= 0 || dto.Quantity > 100)
            {
                return Result<Cart>.Failure(
                    Error.Validation("ErrorType.Validation" , "Must Quatity between 1 to 100"));
            }

            // 2. Check Product
            var product = await _productRepository
                .GetByIdAsync(dto.ProductId);

            if (product is null)
            {
                return Result<Cart>.Failure(
                  Error.NotFound("ErrorType.NotFound", "This Product Not Valid"));
            }

            // 3. Get or initialize the user's cart
            var cartResult = await GetCartAsync(userId);
            Cart cart;
            if (cartResult.IsSuccess)
            {
                cart = cartResult.Value;
            }
            else if (cartResult.Error.Type == ErrorType.NotFound)
            {
                cart = new Cart { UserId = userId };
            }
            else
            {
                return Result<Cart>.Failure(cartResult.Error);
            }

            // 4. Check Existing Item
            var existingItem = cart.Items.FirstOrDefault(
                x => x.ProductId == dto.ProductId);

            var newQuantity =
                (existingItem?.Quantity ?? 0) + dto.Quantity;

            // 5. Validate Available Stock
            if (newQuantity > product.Quantity ||
                newQuantity > 100)
            {
                return Result<Cart>.Failure(
                    Error.Failure(ErrorType.Failure.ToString(), "Requested quantity is unavailable"));
            }

            // 6. Update Existing Item
            if (existingItem is not null)
            {
                existingItem.Quantity = newQuantity;
                existingItem.Price = product.Price;
                existingItem.ProductName = product.NameOfProduct;
                existingItem.PictureUrl = product.ImageUrl;
            }
            else
            {
                // 7. Add New Item
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.NameOfProduct,
                    Price = product.Price,
                    PictureUrl = product.ImageUrl,
                    Quantity = dto.Quantity
                });
            }

            // 8. Save Cart In Redis
            return await _cartRepository.SaveAsync(cart);
        }

        public async Task<Result<Cart>> UpdateQuantityAsync(
     string userId,
    Guid productId,
     int quantity)
        {
            // 1. Validate Quantity
            if (quantity <= 0 || quantity > 100)
            {
                return Result<Cart>.Failure(
                  Error.Validation("ErrorType.validation", "The Quantity must be between 1 to 100"));
            }

            // 2. Get Cart From Redis
            var cartResult = await _cartRepository.GetAsync(userId);
            if (cartResult.IsFailure)
            {
                return Result<Cart>.Failure(cartResult.Error);
            }

            var cart = cartResult.Value;

            // 3. Check Cart Item
            var item = cart.Items.FirstOrDefault(
                x => x.ProductId == productId);

            if (item is null)
            {
                return Result<Cart>.Failure(
                   Error.NotFound("ErrorType.NotFound", "This Item Not Valid"));
            }

            // 4. Get Product From Database
            var product = await _productRepository
                .GetByIdAsync(productId);

            if (product is null)
            {
                return Result<Cart>.Failure(
                   Error.NotFound("ErrorType.NotFound", "This Product Not Valid"));
            }

            // 5. Validate Available Stock
            if (quantity > product.Quantity)
            {
                return Result<Cart>.Failure(
                   Error.Validation("ErrorType.Validation", "This Quatity Not Avalibale In Stock"));
            }

            // 6. Update Cart Item
            item.Quantity = quantity;
            item.Price = product.Price;
            item.ProductName = product.NameOfProduct;
            item.PictureUrl = product.ImageUrl;

            // 7. Save Cart In Redis
            return await _cartRepository.SaveAsync(cart);
        }

        public async Task<Result<Cart>> RemoveItemAsync(
            string userId,
            Guid productId)
        {
            var cartResult = await _cartRepository.GetAsync(userId);
            if (cartResult.IsFailure)
            {
                return Result<Cart>.Failure(cartResult.Error);
            }

            var cart = cartResult.Value;
            var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);
            if (item is null)
            {
                return Result<Cart>.Failure(
                    Error.NotFound("Cart.ItemNotFound", "Item not found in cart."));
            }

            cart.Items.Remove(item);
            if (cart.Items.Count == 0)
            {
                var deleteResult = await _cartRepository.DeleteAsync(userId);
                return deleteResult.IsSuccess
                    ? Result<Cart>.Success(cart)
                    : Result<Cart>.Failure(deleteResult.Error);
            }

            return await _cartRepository.SaveAsync(cart);
        }

        public async Task<Result<bool>> ClearCartAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result<bool>.Failure(
                    Error.Validation(
                        "ErrorType.Validation",
                        "Invalid User Id"));
            }

            var deleteResult = await _cartRepository
                .DeleteAsync(userId);

            if (!deleteResult.IsSuccess)
            {
                return Result<bool>.Failure(
                    deleteResult.Error);
            }

            return Result<bool>.Success(true);
        }
    }
}
