using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using StockManagment.Application.common;
using System.Text.Json;

namespace FarahProject.infrastructure.Repository
{

    public class RedisCartRepository : ICartRepository
    {
        private readonly IDatabase _database;
        private readonly TimeSpan _expiration;

        public RedisCartRepository(
            IConnectionMultiplexer redis,
            IConfiguration configuration)
        {
            _database = redis.GetDatabase();

            var days = configuration.GetValue<int>(
                "CartSettings:ExpirationDays", 7);

            _expiration = TimeSpan.FromDays(days);
        }

        private static string GetKey(string userId)
        {
            return $"cart:{userId}";
        }

        public async Task<Result<Cart>> GetAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result<Cart>.Failure(
                    Error.Validation("Cart.InvalidUserId", "A user ID is required."));
            }

            try
            {
                var data = await _database.StringGetAsync(GetKey(userId));
                if (data.IsNullOrEmpty)
                {
                    return Result<Cart>.Failure(
                        Error.NotFound("Cart.NotFound", "Cart not found."));
                }

                var cart = JsonSerializer.Deserialize<Cart>(data.ToString());
                return cart is null
                    ? Result<Cart>.Failure(Error.Failure("Cart.InvalidData", "Stored cart data is invalid."))
                    : Result<Cart>.Success(cart);
            }
            catch (JsonException)
            {
                return Result<Cart>.Failure(
                    Error.Failure("Cart.InvalidData", "Stored cart data is invalid."));
            }
            catch (RedisException)
            {
                return Result<Cart>.Failure(
                    Error.Failure("Cart.RedisUnavailable", "Unable to retrieve the cart from Redis."));
            }
        }

        public async Task<Result<Cart>> SaveAsync(Cart cart)
        {
            ArgumentNullException.ThrowIfNull(cart);
            if (string.IsNullOrWhiteSpace(cart.UserId))
            {
                return Result<Cart>.Failure(
                    Error.Validation("Cart.InvalidUserId", "A user ID is required."));
            }

            try
            {
                cart.UpdatedAt = DateTime.UtcNow;
                var json = JsonSerializer.Serialize(cart);
                var isSaved = await _database.StringSetAsync(
                    GetKey(cart.UserId),
                    json,
                    _expiration);

                return isSaved
                    ? Result<Cart>.Success(cart)
                    : Result<Cart>.Failure(Error.Failure("Cart.SaveFailed", "Failed to save the cart."));
            }
            catch (JsonException)
            {
                return Result<Cart>.Failure(
                    Error.Failure("Cart.SerializationFailed", "Unable to serialize the cart."));
            }
            catch (RedisException)
            {
                return Result<Cart>.Failure(
                    Error.Failure("Cart.RedisUnavailable", "Unable to save the cart to Redis."));
            }
        }

        public async Task<Result> DeleteAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result.Failure(
                    Error.Validation("Cart.InvalidUserId", "A user ID is required."));
            }

            try
            {
                var isDeleted = await _database.KeyDeleteAsync(GetKey(userId));
                return isDeleted
                    ? Result.Success()
                    : Result.Failure(Error.NotFound("Cart.NotFound", "Cart not found."));
            }
            catch (RedisException)
            {
                return Result.Failure(
                    Error.Failure("Cart.RedisUnavailable", "Unable to delete the cart from Redis."));
            }
        }
    }
}
