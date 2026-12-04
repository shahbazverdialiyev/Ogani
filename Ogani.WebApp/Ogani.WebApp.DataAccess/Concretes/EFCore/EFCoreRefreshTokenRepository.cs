using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Concretes.EFCore
{
    public class EFCoreRefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly OganiDbContext _context;

        public EFCoreRefreshTokenRepository(OganiDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken token) => await _context.RefreshTokens.AddAsync(token);

        public Task<RefreshToken?> GetByHashAsync(string hash) =>
            _context.RefreshTokens.AsNoTracking().SingleOrDefaultAsync(t => t.TokenHash == hash);

        public async Task<bool> RotateAsync(string oldHash, RefreshToken newToken, DateTime now)
        {
            int updated = await _context.RefreshTokens
                .Where(t => t.TokenHash == oldHash && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now)
                                          .SetProperty(t => t.ReplacedByTokenHash, newToken.TokenHash));

            if (updated == 0)
                return false;

            await _context.RefreshTokens.AddAsync(newToken);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task RevokeFamilyAsync(Guid familyId, DateTime now) =>
            _context.RefreshTokens.Where(t => t.FamilyId == familyId && t.RevokedAt == null)
                                  .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));

        public Task RevokeByHashAsync(string hash, DateTime now) =>
            _context.RefreshTokens.Where(t => t.TokenHash == hash && t.RevokedAt == null)
                                  .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));

        public Task<int> DeleteExpiredAsync(DateTime now) =>
            _context.RefreshTokens.Where(t => t.ExpiresAt < now).ExecuteDeleteAsync();
    }
}
