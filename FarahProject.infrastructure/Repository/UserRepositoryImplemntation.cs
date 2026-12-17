using AutoMapper;
using FarahProject.Application.contracts;
using FarahProject.Application.contracts.Repository;
using FarahProject.Application.Dtos;
using FarahProject.infrastructure.Data.DBContext;
using FarahProject.infrastructure.Data.Entities;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StockManagment.Application.common;
using System.Security.Cryptography;
using System.Text;

namespace FarahProject.infrastructure.Repository
{
    public class UserRepositoryImplemntation : IUserRepo
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDBContext _context;
        private readonly IJwtCreator _jwtCreator;
        private readonly GoogleSettings _googleSettings;
        private readonly IEmailSender<ApplicationUser> _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UserRepositoryImplemntation> _logger;
        private readonly IImageRepo _imageRepo;
        private readonly IMapper _mapper;

        public UserRepositoryImplemntation(
              ApplicationDBContext context,
              UserManager<ApplicationUser> userManager,
              IJwtCreator jwtCreator,
              IOptions<GoogleSettings> googleSettings,
              IEmailSender<ApplicationUser> emailSender,
              IConfiguration configuration,
              ILogger<UserRepositoryImplemntation> logger,
              IImageRepo imageRepo, IMapper mapper)
        {
            _context = context;
            _userManager = userManager;
            _jwtCreator = jwtCreator;
            _googleSettings = googleSettings.Value;
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
            _imageRepo = imageRepo;
            _mapper = mapper;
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

        public async Task<Result<bool>> ForgotPasswordAsync(
            ForgotPasswordRequestDto request,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByEmailAsync(request.Email.Trim());

            if (user is null)
            {
                _logger.LogInformation("Password reset email skipped: user was not found.");
                return Result<bool>.Success(true);
            }

            if (!user.isActive)
            {
                _logger.LogInformation("Password reset email skipped: user is inactive.");
                return Result<bool>.Success(true);
            }

            if (user.Email is null || !await _userManager.IsEmailConfirmedAsync(user))
            {
                _logger.LogInformation("Password reset email skipped: email is missing or unconfirmed.");
                return Result<bool>.Success(true);
            }

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            await _emailSender.SendPasswordResetCodeAsync(user, user.Email, code);

            _logger.LogInformation("Password reset email was accepted by the SMTP server.");
            return Result<bool>.Success(true);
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

            var tokens = await IssueTokenPairAsync(userExisting, Guid.NewGuid(), DateTimeOffset.UtcNow.AddDays(7),cancellationToken);
            LoginResponseDtos loginResponse = new LoginResponseDtos { DisplayName = userExisting.DisplayName, Email = userExisting.Email, Token = tokens };

            return Result<LoginResponseDtos>.Success(loginResponse);
        }
        public async Task<Result<bool>> ResetPasswordAsync(
            ResetPasswordRequestDto request,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var invalidCode = Error.Failure(
                "PasswordReset.InvalidCode",
                "الكود غير صحيح أو انتهت صلاحيته.");

            var user = await _userManager.FindByEmailAsync(request.Email.Trim());

            if (user is null ||
                !user.isActive ||
                user.Email is null ||
                !await _userManager.IsEmailConfirmedAsync(user) ||
                !await _userManager.HasPasswordAsync(user))
            {
                return Result<bool>.Failure(invalidCode);
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                request.Code,
                request.NewPassword);

            if (result.Succeeded)
            {
                return Result<bool>.Success(true);
            }

            if (result.Errors.Any(error =>
                error.Code == nameof(IdentityErrorDescriber.InvalidToken)))
            {
                return Result<bool>.Failure(invalidCode);
            }

            return Result<bool>.Failure(Error.Failure(
                "PasswordReset.Failed",
                string.Join(" ", result.Errors.Select(error => error.Description))));
        }
        private static string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);
            return Convert.ToHexString(SHA256.HashData(bytes));
        }

        private async Task<TokenResponseDto> IssueTokenPairAsync(
            ApplicationUser user,
            Guid sessionId,
            DateTimeOffset expiresAtUtc,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var userName = await _userManager.GetUserNameAsync(user)
                ?? throw new InvalidOperationException("The user has no username.");

            var roles = await _userManager.GetRolesAsync(user);

            // استدعاء ميثود CreateToken الموجودة عندك
            var accessToken = _jwtCreator.CreateToken(
                user.Email,
                userName,
                user.Id,
                roles,
                cancellationToken);

            var refreshToken = WebEncoders.Base64UrlEncode(
                RandomNumberGenerator.GetBytes(32));

            var entity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                SessionId = sessionId,
                UserId = user.Id,
                TokenHash = HashRefreshToken(refreshToken),
                ExpiresAtUtc = expiresAtUtc
            };

            _context.RefreshTokens.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return new TokenResponseDto(accessToken, refreshToken, expiresAtUtc);
        }
        public async Task<Result<TokenResponseDto>> RefreshAsync(RefreshTokenRequestDto request,CancellationToken cancellationToken = default)
        {
            var invalidToken = Error.Failure(
                "Auth.InvalidRefreshToken",
                "الجلسة غير صالحة. سجّل الدخول مرة تانية.");

            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Result<TokenResponseDto>.Failure(invalidToken);
            }

            var tokenHash = HashRefreshToken(request.RefreshToken);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);


            var currentToken = await _context.RefreshTokens
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    token => token.TokenHash == tokenHash,
                    cancellationToken);

            var now = DateTimeOffset.UtcNow;

            if (currentToken is null ||
                currentToken.RevokedAtUtc.HasValue ||
                currentToken.ExpiresAtUtc <= now)
            {
                return Result<TokenResponseDto>.Failure(invalidToken);
            }

            // ينجح التحديث لطلب واحد فقط، حتى لو وصل طلبان بنفس الرمز.
            var updatedRows = await _context.RefreshTokens
                .Where(token =>
                    token.Id == currentToken.Id &&
                    token.UsedAtUtc == null &&
                    token.RevokedAtUtc == null &&
                    token.ExpiresAtUtc > now)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(
                        token => token.UsedAtUtc,
                        (DateTimeOffset?)now),
                    cancellationToken);

            if (updatedRows == 0)
            {
                // الرمز لم يعد متاحًا للاستهلاك. ألغِ الجلسة المرتبطة به.
                await _context.RefreshTokens
                    .Where(token =>
                        token.SessionId == currentToken.SessionId &&
                        token.RevokedAtUtc == null)
                    .ExecuteUpdateAsync(
                        update => update.SetProperty(
                            token => token.RevokedAtUtc,
                            (DateTimeOffset?)now),
                        cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return Result<TokenResponseDto>.Failure(invalidToken);
            }

            var user = await _userManager.FindByIdAsync(currentToken.UserId);

            if (user is null || !user.isActive)
            {
                return Result<TokenResponseDto>.Failure(invalidToken);
            }

            var tokens = await IssueTokenPairAsync(
                user,
                currentToken.SessionId,
                currentToken.ExpiresAtUtc,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result<TokenResponseDto>.Success(tokens);
        }

        public async Task<Result<string>> UplaodUserImage(string userId, UploadProfileImageRequest image, CancellationToken cancellationToken = default)
        {
            var user =await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return Result<string>.Failure(Error.NotFound("ErrorType.notFound", "User not found."));
            }
            var imagePath = await _imageRepo.SaveImageAsync(image.Image, userId);
            if(imagePath is null)
            {
                return Result<string>.Failure(Error.Failure("ErrorType.internalError", "Failed to save image."));
            }
            var previousImageUrl = user.ImageURl;
            user.ImageURl = imagePath;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                user.ImageURl = previousImageUrl;

                 
                var filePath = Path.Combine(
                    "wwwroot", "uploads", user.Id, Path.GetFileName(imagePath));

                File.Delete(filePath);

                return Result<string>.Failure(
                    Error.Failure("User.ImageUpdateFailed", "Could not update the profile image."));
            }
            else
            {
                var filePath2 = Path.Combine(
              "wwwroot", "uploads", user.Id, Path.GetFileName(previousImageUrl));
                File.Delete(filePath2);
                return Result<string>.Success(imagePath);
            }
       
        }

        public async Task<Result<GetProfileDataDto>> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return Result<GetProfileDataDto>.Failure(Error.NotFound("ErrorType.notFound", "User not found."));
            }

            var profileData= _mapper.Map<GetProfileDataDto>(user);
            return Result<GetProfileDataDto>.Success(profileData);

        }

        public async Task<Result<GetProfileDataDto>> UpdateUserProfileAsync(string userId, UpdateProfileRequestDto request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return Result<GetProfileDataDto>.Failure(Error.NotFound("ErrorType.notFound", "User not found."));
            }

            if (request.DisplayName is null && request.UserName is null && request.Email is null && request.PhoneNumber is null)
            {
                return Result<GetProfileDataDto>.Failure(
                    Error.Validation("User.ProfileUpdateEmpty", "At least one profile field must be provided."));
            }

            if ((request.DisplayName is not null && string.IsNullOrWhiteSpace(request.DisplayName)) ||
                (request.UserName is not null && string.IsNullOrWhiteSpace(request.UserName)) ||
                (request.Email is not null && string.IsNullOrWhiteSpace(request.Email)) ||
                (request.PhoneNumber is not null && string.IsNullOrWhiteSpace(request.PhoneNumber)))
            {
                return Result<GetProfileDataDto>.Failure(
                    Error.Validation("User.ProfileUpdateInvalid", "Provided profile fields cannot be empty."));
            }

            if (request.Email is not null)
            {
                var existingEmail = await _userManager.FindByEmailAsync(request.Email);
                if (existingEmail is not null && existingEmail.Id != user.Id)
                {
                    return Result<GetProfileDataDto>.Failure(
                        Error.Conflict("ErrorType.conflict", "A user with this email already exists."));
                }

                user.Email = request.Email;
            }

            if (request.UserName is not null)
            {
                var existingUserName = await _userManager.FindByNameAsync(request.UserName);
                if (existingUserName is not null && existingUserName.Id != user.Id)
                {
                    return Result<GetProfileDataDto>.Failure(
                        Error.Conflict("ErrorType.conflict", "A user with this username already exists."));
                }

                user.UserName = request.UserName;
            }

            if (request.DisplayName is not null)
            {
                user.DisplayName = request.DisplayName;
            }

            if (request.PhoneNumber is not null)
            {
                user.PhoneNumber = request.PhoneNumber;
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = string.Join(", ", updateResult.Errors.Select(error => error.Description));
                return Result<GetProfileDataDto>.Failure(
                    Error.Validation("User.ProfileUpdateFailed", errors));
            }

            return Result<GetProfileDataDto>.Success(_mapper.Map<GetProfileDataDto>(user));
        }
    }
}