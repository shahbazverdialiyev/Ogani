using Microsoft.AspNetCore.Identity;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DataAccess.UnitOfWork;
using Ogani.WebApp.DTOs.Auth;
using Ogani.WebApp.DTOs.RefreshToken;
using Ogani.WebApp.Entities.Identity;
using System.Security.Cryptography;
using System.Text;

namespace Ogani.WebApp.Business.Services
{
    public class RefreshTokenManager : IRefreshTokenService
    {
        private const int RefreshTokenDays = 7;

        private readonly IUoW _uow;
        private readonly UserManager<AppUser> _userManager;

        public RefreshTokenManager(IUoW uow, UserManager<AppUser> userManager)
        {
            _uow = uow;
            _userManager = userManager;
        }

        public async Task<string> CreateAsync(AppUserDTO user)
        {
            string raw = GenerateToken();
            DateTime now = DateTime.UtcNow;

            await _uow.RefreshTokenRepository.AddAsync(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = Hash(raw),
                FamilyId = Guid.NewGuid(),
                SecurityStamp = user.SecurityStamp,
                CreatedAt = now,
                ExpiresAt = now.AddDays(RefreshTokenDays)
            });
            await _uow.SaveChangesAsync();

            return raw;
        }

        public async Task<RefreshResultDTO> RefreshAsync(string rawToken)
        {
            if (string.IsNullOrWhiteSpace(rawToken))
                throw Invalid();

            var repository = _uow.RefreshTokenRepository;
            DateTime now = DateTime.UtcNow;
            string hash = Hash(rawToken);

            var stored = await repository.GetByHashAsync(hash) ?? throw Invalid();

            if (stored.RevokedAt != null)
            {
                await repository.RevokeFamilyAsync(stored.FamilyId, now);
                throw Invalid();
            }

            if (stored.ExpiresAt <= now)
                throw Invalid();

            var user = await _userManager.FindByIdAsync(stored.UserId);
            if (user is null
                || user.SecurityStamp != stored.SecurityStamp
                || await _userManager.IsLockedOutAsync(user))
            {
                await repository.RevokeFamilyAsync(stored.FamilyId, now);
                throw Invalid();
            }

            string newRaw = GenerateToken();

            var newToken = new RefreshToken
            {
                UserId = stored.UserId,
                TokenHash = Hash(newRaw),
                FamilyId = stored.FamilyId,
                SecurityStamp = stored.SecurityStamp,
                CreatedAt = now,
                ExpiresAt = stored.ExpiresAt
            };

            if (!await repository.RotateAsync(hash, newToken, now))
            {
                await repository.RevokeFamilyAsync(stored.FamilyId, now);
                throw Invalid();
            }

            return new RefreshResultDTO(stored.UserId, newRaw);
        }

        public async Task RevokeAsync(string? rawToken)
        {
            if (string.IsNullOrWhiteSpace(rawToken))
                return;

            await _uow.RefreshTokenRepository.RevokeByHashAsync(Hash(rawToken), DateTime.UtcNow);
        }

        public async Task RevokeAllAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            await _userManager.UpdateSecurityStampAsync(user);
        }

        private static BusinessException Invalid() => new("Invalid refresh token.");

        private static string GenerateToken() =>
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        private static string Hash(string raw) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
    }
}