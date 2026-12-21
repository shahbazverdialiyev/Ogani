using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.AppUserDTO
{
    public class UpdateUserRolesDTO
    {
        public string UserId { get; init; } = null!;
        public List<string> Roles { get; init; } = [];
    }
}
