using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.AppUserDTO
{
    public class AppUserDetailReadDTO : AppUserReadDTO
    {
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public int AccessFailedCount { get; init; }
    }
}
