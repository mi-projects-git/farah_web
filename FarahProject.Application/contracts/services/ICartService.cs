using FarahProject.Application.Dtos;
using FarahProject.Domain.Entity;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.contracts.services
{
    public interface ICartService
    {
        Task<Result<Cart>> GetCartAsync(string userId);

        Task<Result<Cart>> AddItemAsync(
            string userId,
            AddCartItemDto dto);

        Task<Result<Cart>> UpdateQuantityAsync(
            string userId,
            Guid productId,
            int quantity);

        Task<Result<Cart>> RemoveItemAsync(
            string userId,
            Guid productId);

        Task<Result<bool>> ClearCartAsync(
    string userId);
    }
}
