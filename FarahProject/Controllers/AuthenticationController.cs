using AcadmyCourses.IDentity.Api.Controllers;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FarahProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : BaseApiController
    {
        private readonly IUserService _userService;
        public AuthenticationController(IUserService userService)
        {
           _userService = userService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDtos request,CancellationToken token=default!)
        {
            var result =await _userService.LoginAsync(request, token);
            return HandleResult(result);
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] UserRequestDtos request, CancellationToken token = default!)
        {
            var result = await _userService.RegisterAsync(request, token);
            return HandleResult(result);
        }
        [HttpPost("google-login")]
        public async Task<IActionResult> LoginUsingGoogle([FromBody] GoogleLoginRequestDtos request, CancellationToken cancellationToken = default!)
        {
            var result = await _userService.GoogleLoginAsync(request, cancellationToken);
            return HandleResult(result);
        }
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordRequestDto request, CancellationToken cancellationToken = default!)
        {
            var userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userService.ChangePasswordAsync(userID, request, cancellationToken);
            return HandleResult(result);
        }
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPasswordAsync( [FromBody] ForgotPasswordRequestDto request,CancellationToken cancellationToken = default)
        {
            var result = await _userService.ForgotPasswordAsync(request, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            var result = await _userService.ResetPasswordAsync(request, cancellationToken);
            return HandleResult(result);
        }
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request,CancellationToken cancellationToken)
        {
            var result = await _userService.RefreshAsync(request, cancellationToken);
            return HandleResult(result);
        }
    }
}
