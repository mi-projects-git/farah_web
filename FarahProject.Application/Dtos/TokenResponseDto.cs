using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Dtos
{

    public sealed record TokenResponseDto(
        string AccessToken,
        string RefreshToken,
        DateTimeOffset RefreshTokenExpiresAtUtc);
}
