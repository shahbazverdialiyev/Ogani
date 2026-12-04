using Ogani.WebApp.DTOs.Auth;
using Ogani.WebApp.DTOs.RefreshToken;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(AppUserDTO user);
        Task<RefreshResultDTO> RefreshAsync(string rawToken);
        Task RevokeAsync(string? rawToken);
        Task RevokeAllAsync(string userId);
    }
}
