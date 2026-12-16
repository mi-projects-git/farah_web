using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Data.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;
        public ApplicationUser User { get; set; }
        public DateTimeOffset ExpiresAtUtc { get; set; }
        public DateTimeOffset? UsedAtUtc { get; set; }
        public DateTimeOffset? RevokedAtUtc { get; set; }
    }
}
