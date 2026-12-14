using FarahProject.Application.contracts;
using FarahProject.Application.contracts.Repository;
using FarahProject.Application.Dtos;
using FarahProject.infrastructure.Data.DBContext;
using FarahProject.infrastructure.Data.Entities;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StockManagment.Application.common;

namespace FarahProject.infrastructure.Repository
{
    public class UserRepositoryImplemntation : IUserRepo
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDBContext _context;
        private readonly IJwtCreator _jwtCreator;
        private readonly GoogleSettings _googleSettings;
        public UserRepositoryImplemntation(ApplicationDBContext context,UserManager<ApplicationUser> userManager, IJwtCreator jwtCreator, IOptions<GoogleSettings> googleSettings)
        {
            _userManager = userManager;
            _jwtCreator = jwtCreator;
            _googleSettings = googleSettings.Value ;
            _context= context;
        }

        public async Task<Result<bool>> ChangePasswordAsync(string userId, ChangePasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            var user =await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
              return Result<bool>.Failure(Error.NotFound("ErrorType.notFound", "User not found."));
            }
            var checkPassword = await _userManager.CheckPasswordAsync(user, request.CurrentPassword);
            if(!checkPassword)
            {
                return Result<bool>.Failure(Error.NotFound("ErrorType.notFound", "Current password is incorrect."));
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<bool>.Failure(Error.Failure("ErrorType.badRequest", errors));
            }

            return Result<bool>.Success(true);
        }

        public async Task<Result<UserResponseDtos>> CreateUserAsync(
      UserRequestDtos userDto,
      CancellationToken cancellationToken = default)
        {
            // Check if email already exists
            var existingUser =
                await _userManager.FindByEmailAsync(userDto.Email);

            if (existingUser is not null)
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Conflict(
                        "ErrorType.conflict",
                        "A user with this email already exists."));
            }

            // Check if username already exists
            var existingUserName =
                await _userManager.FindByNameAsync(userDto.UserName);

            if (existingUserName is not null)
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Conflict(
                        "ErrorType.conflict",
                        "A user with this username already exists."));
            }

            // Create user
            var user = new ApplicationUser
            {
                UserName = userDto.UserName,
                DisplayName = userDto.DisplayName,
                Email = userDto.Email,
                isActive = true
            };

            var result = await _userManager.CreateAsync(
                user, userDto.Password);

            // Handle Identity errors
            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "ErrorType.badRequest",
                        errors));
            }

            // Generate JWT token
            var token = _jwtCreator.CreateToken(
                user.Email,
                user.UserName,
                user.Id,
                [],
                cancellationToken);

            // Prepare response
            var userResponse = new UserResponseDtos
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = token
            };

            return Result<UserResponseDtos>.Success(userResponse);
        }

        public async Task<Result<UserResponseDtos>> GoogleLoginAsync(
    GoogleLoginRequestDtos request,
    CancellationToken cancellationToken = default)
        {
            // 1. Validate Google configuration
            if (string.IsNullOrWhiteSpace(_googleSettings.ClientId))
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "Google.ConfigurationError",
                        "Google Client ID is not configured."));
            }

            // 2. Validate request
            if (string.IsNullOrWhiteSpace(request.IdToken))
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "Google.TokenRequired",
                        "Google ID token is required."));
            }

            // 3. Validate Google Token
            GoogleJsonWebSignature.Payload payload;

            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(
                    request.IdToken,
                    new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience = new[]
                        {
                    _googleSettings.ClientId
                        }
                    });
            }
            catch (InvalidJwtException)
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "Google.InvalidToken",
                        "Invalid or expired Google token."));
            }

            // 4. Validate Google Email
            if (!payload.EmailVerified ||
                string.IsNullOrWhiteSpace(payload.Email))
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "Google.EmailNotVerified",
                        "Google email is not verified."));
            }

            // 5. Find existing Google account
            var user = await _userManager.FindByLoginAsync(
                "Google",
                payload.Subject);

            // 6. Create user if not found
            if (user is null)
            {
                var existingUser =
                    await _userManager.FindByEmailAsync(payload.Email);

                if (existingUser is not null)
                {
                    return Result<UserResponseDtos>.Failure(
                        Error.Conflict(
                            "Google.AccountExists",
                            "Sign in to your existing account and link Google."));
                }

                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        cancellationToken);

                user = new ApplicationUser
                {
                    UserName = $"google_{payload.Subject}",
                    DisplayName = payload.Name ?? payload.Email,
                    Email = payload.Email,
                    EmailConfirmed = false,
                    isActive = true
                };

                var createResult =
                    await _userManager.CreateAsync(user);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ",
                        createResult.Errors.Select(e => e.Description));

                    await transaction.RollbackAsync(cancellationToken);

                    return Result<UserResponseDtos>.Failure(
                        Error.Failure(
                            "Google.CreateUserFailed",
                            errors));
                }

                // 7. Link Google account
                var loginInfo = new UserLoginInfo(
                    "Google",
                    payload.Subject,
                    "Google");

                var loginResult =
                    await _userManager.AddLoginAsync(user, loginInfo);

                if (!loginResult.Succeeded)
                {
                    var errors = string.Join(", ",
                        loginResult.Errors.Select(e => e.Description));

                    await transaction.RollbackAsync(cancellationToken);

                    return Result<UserResponseDtos>.Failure(
                        Error.Failure(
                            "Google.LinkAccountFailed",
                            errors));
                }

                await transaction.CommitAsync(cancellationToken);
            }

            // 8. Check account status
            if (!user.isActive)
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "Google.AccountInactive",
                        "This account is inactive."));
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return Result<UserResponseDtos>.Failure(
                    Error.Failure(
                        "Google.AccountLocked",
                        "This account is locked."));
            }

            // 9. Generate application JWT
            var token = _jwtCreator.CreateToken(
                user.Email,
                user.UserName,
                user.Id,
                [],
                cancellationToken);

            // 10. Prepare response
            var userResponse = new UserResponseDtos
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = token
            };

            return Result<UserResponseDtos>.Success(userResponse);
        }

        public async Task<Result<LoginResponseDtos>> LoginAsync(LoginRequestDtos loginDto, CancellationToken cancellationToken = default)
        {
            var userExisting = await _userManager.FindByEmailAsync(loginDto.Email);
            if(userExisting is null)
            {
                return Result<LoginResponseDtos>.Failure(Error.NotFound("ErrorType.notFound", "User not found."));
            }
            var userIsValid = await _userManager.CheckPasswordAsync(userExisting, loginDto.Password);
            if (!userIsValid)
            {
                return Result<LoginResponseDtos>.Failure(Error.Unauthorized("ErrorType.unauthorized", "Invalid credentials."));
            }

            var token = _jwtCreator.CreateToken(userExisting.Email, userExisting.UserName, userExisting.Id, [], cancellationToken);
            LoginResponseDtos loginResponse = new LoginResponseDtos { DisplayName = userExisting.DisplayName, Email = userExisting.Email, Token = token };

            return Result<LoginResponseDtos>.Success(loginResponse);
        }
    }
}