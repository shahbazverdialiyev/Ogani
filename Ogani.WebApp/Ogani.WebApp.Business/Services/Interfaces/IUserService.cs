using Ogani.WebApp.DTOs.AppUserDTO;
using Ogani.WebApp.DTOs.Client;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IUserService
    {
        Task<PagedResultDTO<AppUserReadDTO>> GetPagedAsync(AppUserFilterDTO filter);
        Task<AppUserDetailReadDTO> GetByIdAsync(string id);
        Task<List<string>> GetAllRolesAsync();
        Task UpdateRolesAsync(UpdateUserRolesDTO dto, string currentUserId);
        Task LockAsync(string id, DateTimeOffset? until, string currentUserId);
        Task UnlockAsync(string id);
        Task DeleteAsync(string id, string currentUserId);
    }
}