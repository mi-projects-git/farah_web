using AutoMapper;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using FarahProject.Application.Specefication;
using FarahProject.Domain.contract;
using FarahProject.infrastructure.Configutations;
using StockManagment.Application.common;

namespace FarahProject.Application.services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUniteWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUniteWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<CreateCategoryResponseDto>> CreateCategoryAsync(CreateCategoryRequestDto request, CancellationToken cancellation)
        {
            var specificationCategory = new CheckCateogryExsistSpecification(request.Name);
            var categoryExsist = await _unitOfWork.GetRepository<Category>().ListAsync(specificationCategory, cancellation);
            if(categoryExsist.Any())
            {
                return Result<CreateCategoryResponseDto>.Failure(Error.Conflict("ErrorType.Confilct", "Category already exists."));
            }
            var newCategory = new Category()
            {
                Name = request.Name,
                Description = request.Description,
                //CreateAt = DateTime.UtcNow
            };
             _unitOfWork.GetRepository<Category>().InsertData(newCategory, cancellation);
            var result = await _unitOfWork.SaveChangesAsync(cancellation);
           if(result==0)
           {
                return Result<CreateCategoryResponseDto>.Failure(Error.Failure("ErrorType.BadRequest", "Failed to create category."));
           }
            var response = new CreateCategoryResponseDto()
            {
                Id = newCategory.Id,
                Name = newCategory.Name,
                Description = newCategory.Description
            };
            return Result<CreateCategoryResponseDto>.Success(response);
        }

        public async Task<Result<IReadOnlyList<CreateCategoryResponseDto>>> GetAllCategoriesAsync(CancellationToken cancellation)
        {
            var categories = await _unitOfWork.GetRepository<Category>().ListAllAsync(cancellation);
            var response = categories
                .Select(category => new CreateCategoryResponseDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description
                })
                .ToList();

            return Result<IReadOnlyList<CreateCategoryResponseDto>>.Success(response);
        }

        public async Task<Result<CreateCategoryResponseDto>> GetCategoryByIdAsync(int id, CancellationToken cancellation)
        {
            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(id, cancellation);
            if (category is null)
            {
                return Result<CreateCategoryResponseDto>.Failure(Error.NotFound("ErrorType.NotFound", "Category not found."));
            }

            var response = new CreateCategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return Result<CreateCategoryResponseDto>.Success(response);
        }

        public async Task<Result<CreateCategoryResponseDto>> UpdateCategoryAsync(int id, UpdateCategoryRequestDto request, CancellationToken cancellation)
        {
            var repository = _unitOfWork.GetRepository<Category>();
            var category = await repository.GetByIdAsync(id, cancellation);
            if (category is null)
            {
                return Result<CreateCategoryResponseDto>.Failure(Error.NotFound("ErrorType.NotFound", "Category not found."));
            }

            var specificationCategory = new CheckCateogryExsistSpecification(request.Name);
            var matchingCategories = await repository.ListAsync(specificationCategory, cancellation);
            if (matchingCategories.Any(existingCategory => existingCategory.Id != id))
            {
                return Result<CreateCategoryResponseDto>.Failure(Error.Conflict("ErrorType.Confilct", "Category already exists."));
            }

            category.Name = request.Name;
            category.Description = request.Description;
            repository.UpdateData(category, cancellation);

            var result = await _unitOfWork.SaveChangesAsync(cancellation);
            if (result == 0)
            {
                return Result<CreateCategoryResponseDto>.Failure(Error.Failure("ErrorType.BadRequest", "Failed to update category."));
            }

            var response = new CreateCategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return Result<CreateCategoryResponseDto>.Success(response);
        }

        public async Task<Result<bool>> DeleteCategoryAsync(int id, CancellationToken cancellation)
        {
            var repository = _unitOfWork.GetRepository<Category>();
            var category = await repository.GetByIdAsync(id, cancellation);
            if (category is null)
            {
                return Result<bool>.Failure(Error.NotFound("ErrorType.NotFound", "Category not found."));
            }

            repository.DeleteData(category, cancellation);
            var result = await _unitOfWork.SaveChangesAsync(cancellation);
            if (result == 0)
            {
                return Result<bool>.Failure(Error.Failure("ErrorType.BadRequest", "Failed to delete category."));
            }

            return Result<bool>.Success(true);
        }
    }
}
