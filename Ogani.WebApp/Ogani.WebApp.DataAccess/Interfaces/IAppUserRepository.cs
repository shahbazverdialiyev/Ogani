using Ogani.WebApp.Entities.Identity;

namespace Ogani.WebApp.DataAccess.Interfaces
{
    public interface IAppUserRepository
    {
        Task<(IReadOnlyList<AppUser> Items, int TotalCount)> GetPagedAsync(string? search, string? role, bool? isLocked, string? excludeUserId, int page, int pageSize);

        Task<Dictionary<string, List<string>>> GetRolesAsync(IEnumerable<string> userIds);

        Task<int> CountUsersInRoleAsync(string roleName);

        Task<bool> HasActiveOrdersAsync(string userId);
    }
}
