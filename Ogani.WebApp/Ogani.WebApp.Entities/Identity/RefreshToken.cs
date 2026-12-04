using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Entities.Identity
{
    public class RefreshToken
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public string TokenHash { get; set; } = null!;
        public Guid FamilyId { get; set; }
        public string SecurityStamp { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? ReplacedByTokenHash { get; set; }

        public bool IsRevoked => RevokedAt != null;
        public bool IsExpired(DateTime now) => ExpiresAt <= now;
    }
}
