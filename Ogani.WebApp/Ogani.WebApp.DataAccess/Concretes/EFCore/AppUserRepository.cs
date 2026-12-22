using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities.Enums;
using Ogani.WebApp.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Concretes.EFCore
{
    public class AppUserRepository : IAppUserRepository
    {
        private readonly OganiDbContext _context;
        public AppUserRepository(OganiDbContext context)
        {
            _context = context;
        }

        public async Task<(IReadOnlyList<AppUser> Items, int TotalCount)> GetPagedAsync(string? search, string? role, bool? isLocked, string? excludeUserId, int page, int pageSize)
        {
            var query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(u => u.UserName!.Contains(s) || u.Email!.Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                var normalized = role.Trim().ToUpperInvariant();
                query = query.Where(u => _context.UserRoles.Any(ur =>
                    ur.UserId == u.Id &&
                    _context.Roles.Any(r => r.Id == ur.RoleId && r.NormalizedName == normalized)));
            }

            if (isLocked.HasValue)
            {
                var now = DateTimeOffset.UtcNow;
                query = isLocked.Value
                    ? query.Where(u => u.LockoutEnd != null && u.LockoutEnd > now)
                    : query.Where(u => u.LockoutEnd == null || u.LockoutEnd <= now);
            }

            if (!string.IsNullOrWhiteSpace(excludeUserId))
            {
                query = query.Where(u => u.Id != excludeUserId);
            }

            var total = await query.CountAsync();

            var items = await query.OrderBy(u => u.UserName)
                                    .Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            return (items, total);
        }

        public async Task<Dictionary<string, List<string>>> GetRolesAsync(IEnumerable<string> userIds)
        {
            var ids = userIds.ToList();

            var rows = await _context.UserRoles
                             .Where(ur => ids.Contains(ur.UserId))
                             .Join(_context.Roles,
                             ur => ur.RoleId,
                             r => r.Id,
                             (ur, r) => new { ur.UserId, RoleName = r.Name! })
                            .ToListAsync();

            return rows.GroupBy(x => x.UserId)
                       .ToDictionary(g => g.Key, g => g.Select(x => x.RoleName).ToList());
        }

        public async Task<int> CountUsersInRoleAsync(string roleName)
        {
            var normalized = roleName.ToUpperInvariant();

            return await _context.UserRoles
                         .Join(_context.Roles.Where(r => r.NormalizedName == normalized),
                         ur => ur.RoleId,
                         r => r.Id,
                         (ur, r) => ur)
                        .CountAsync();
        }

        public async Task<bool> HasActiveOrdersAsync(string userId)
        {
            return await _context.Orders.AnyAsync(o => o.UserId == userId &&
                                                       o.OrderStatus != OrderStatus.Delivered &&
                                                       o.OrderStatus != OrderStatus.Cancelled);
        }
    }
}