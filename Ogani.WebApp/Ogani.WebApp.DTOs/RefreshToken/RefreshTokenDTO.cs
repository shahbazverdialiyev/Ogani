using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.RefreshToken
{
    public class RefreshTokenDTO
    {
        public string RefreshToken { get; set; } = null!;
    }

    public record RefreshResultDTO(string UserId, string RefreshToken);
}
