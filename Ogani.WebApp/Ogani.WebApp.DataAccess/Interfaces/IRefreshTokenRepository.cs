using Ogani.WebApp.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByHashAsync(string hash);
        Task<bool> RotateAsync(string oldHash, RefreshToken newToken, DateTime now);
        Task RevokeFamilyAsync(Guid familyId, DateTime now);
        Task RevokeByHashAsync(string hash, DateTime now);
        Task<int> DeleteExpiredAsync(DateTime now);
    }
}
