using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.AppUserDTO
{
    public class AppUserReadDTO
    {
        public string Id { get; init; } = null!;
        public string UserName { get; init; } = null!;
        public string Email { get; init; } = null!;
        public bool EmailConfirmed { get; init; }
        public bool IsLocked { get; init; }
        public DateTimeOffset? LockoutEnd { get; init; }
        public List<string> Roles { get; init; } = [];
    }
}
