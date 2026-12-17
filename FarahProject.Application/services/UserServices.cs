using FarahProject.Application.contracts.Repository;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using StockManagment.Application.common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.services
{
    public class UserServices : IUserService

    {
        private readonly IUserRepo _userRepo;
        public UserServices(IUserRepo userRepo)
        {
                    _userRepo = userRepo;
        }
        public async Task<Result<LoginResponseDtos>> LoginAsync(LoginRequestDtos loginDto, CancellationToken token)
        {
            return await _userRepo.LoginAsync(loginDto, token);
        }

        public async Task<Result<UserResponseDtos>> RegisterAsync(UserRequestDtos registerDto, CancellationToken token)
        {
            return await _userRepo.CreateUserAsync(registerDto, token);
        }
       public async Task<Result<UserResponseDtos>> GoogleLoginAsync(GoogleLoginRequestDtos request, CancellationToken cancellationToken = default)
        {

            return await _userRepo.GoogleLoginAsync(request, cancellationToken);
        }

        public async Task<Result<bool>> ChangePasswordAsync(string userId, ChangePasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            return await _userRepo.ChangePasswordAsync(userId, request, cancellationToken);
        }

        public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            return await _userRepo.ForgotPasswordAsync(request, cancellationToken);
        }

        public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            return await _userRepo.ResetPasswordAsync(request, cancellationToken);
        }

        public async Task<Result<TokenResponseDto>> RefreshAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
        {
            return await _userRepo.RefreshAsync(request, cancellationToken);
        }

        public async  Task<Result<string>> UplaodUserImage(string userId, UploadProfileImageRequest image, CancellationToken cancellationToken = default)
        {
            return await _userRepo.UplaodUserImage(userId, image, cancellationToken);
        }
        
        public async Task<Result<GetProfileDataDto>> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _userRepo.GetUserProfileAsync(userId, cancellationToken);
        }

        public async Task<Result<GetProfileDataDto>> UpdateUserProfileAsync(string userId, UpdateProfileRequestDto request, CancellationToken cancellationToken = default)
        {
            return await _userRepo.UpdateUserProfileAsync(userId, request, cancellationToken);
        }

    }
}
