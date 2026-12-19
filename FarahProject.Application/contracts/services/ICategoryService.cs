using FarahProject.Application.Dtos;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.contracts.services
{
    public interface ICategoryService
    {
        Task<Result<CreateCategoryResponseDto>> CreateCategoryAsync(CreateCategoryRequestDto request, CancellationToken cancellation);
        Task<Result<IReadOnlyList<CreateCategoryResponseDto>>> GetAllCategoriesAsync(CancellationToken cancellation);
        Task<Result<CreateCategoryResponseDto>> GetCategoryByIdAsync(int id, CancellationToken cancellation);
        Task<Result<CreateCategoryResponseDto>> UpdateCategoryAsync(int id, UpdateCategoryRequestDto request, CancellationToken cancellation);
        Task<Result<bool>> DeleteCategoryAsync(int id, CancellationToken cancellation);
    }
}
