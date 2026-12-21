using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.AppUserDTO
{
    public class AppUserFilterDTO
    {
        public string? Search { get; init; }
        public string? Role { get; init; }
        public bool? IsLocked { get; init; }
        public string? ExcludeUserId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
