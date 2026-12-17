using FarahProject.Application.Dtos;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.contracts.Repository
{
    public interface IUserRepo
    {
        Task<Result<UserResponseDtos>> CreateUserAsync(UserRequestDtos userDto , CancellationToken cancellationToken = default);
        Task<Result<LoginResponseDtos>> LoginAsync(LoginRequestDtos loginDto, CancellationToken cancellationToken = default);
        Task<Result<UserResponseDtos>> GoogleLoginAsync(GoogleLoginRequestDtos request,CancellationToken cancellationToken = default);
        Task<Result<bool>> ChangePasswordAsync(string userId,ChangePasswordRequestDto request, CancellationToken cancellationToken = default);
        Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDto request,CancellationToken cancellationToken = default);

        Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequestDto request,CancellationToken cancellationToken = default);
        Task<Result<TokenResponseDto>> RefreshAsync(RefreshTokenRequestDto request,CancellationToken cancellationToken = default);
        Task<Result<string>> UplaodUserImage(string userId,UploadProfileImageRequest image , CancellationToken cancellationToken = default);
        Task<Result<GetProfileDataDto>> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result<GetProfileDataDto>> UpdateUserProfileAsync(string userId, UpdateProfileRequestDto request, CancellationToken cancellationToken = default);

    }
}
