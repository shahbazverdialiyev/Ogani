using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DataAccess.UnitOfWork;
using Ogani.WebApp.DTOs.AppUserDTO;
using Ogani.WebApp.DTOs.Client;
using Ogani.WebApp.Entities.Identity;

namespace Ogani.WebApp.Business.Services
{
    public class AppUserManager : IUserService
    {
        private const string AdminRole = "Admin";

        private readonly IUoW _uow;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IRefreshTokenService _refreshTokenManager;
        private readonly IMapper _mapper;
        private readonly IValidator<UpdateUserRolesDTO> _updateUserRolesValidator;

        public AppUserManager(IUoW uow, UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager, IRefreshTokenService refreshTokenManager, IMapper mapper, IValidator<UpdateUserRolesDTO> updateUserRolesValidator)
        {
            _uow = uow;
            _userManager = userManager;
            _roleManager = roleManager;
            _refreshTokenManager = refreshTokenManager;
            _mapper = mapper;
            _updateUserRolesValidator = updateUserRolesValidator;
        }

        public async Task<PagedResultDTO<AppUserReadDTO>> GetPagedAsync(AppUserFilterDTO f)
        {
            var (users, total) = await _uow.AppUserRepository.GetPagedAsync(
                f.Search, f.Role, f.IsLocked, f.ExcludeUserId, f.Page, f.PageSize);

            var rolesMap = await _uow.AppUserRepository.GetRolesAsync(users.Select(u => u.Id));

            var items = _mapper.Map<List<AppUserReadDTO>>(users);
            foreach (var item in items)
                item.Roles.AddRange(rolesMap.TryGetValue(item.Id, out var roles) ? roles : new List<string>());

            return new PagedResultDTO<AppUserReadDTO>
            {
                Items = items,
                TotalItems = total,
                PageIndex = f.Page,
                PageSize = f.PageSize
            };
        }

        public async Task<AppUserDetailReadDTO> GetByIdAsync(string id)
        {
            var user = await GetUserOrThrowAsync(id);
            var dto = _mapper.Map<AppUserDetailReadDTO>(user);
            dto.Roles.AddRange(await _userManager.GetRolesAsync(user));
            return dto;
        }

        public async Task<List<string>> GetAllRolesAsync()
            => await _roleManager.Roles.Select(r => r.Name!).OrderBy(n => n).ToListAsync();

        public async Task UpdateRolesAsync(UpdateUserRolesDTO dto, string currentUserId)
        {
            var validationResult = await _updateUserRolesValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
                throw new BusinessValidationException(validationResult.Errors);

            var user = await GetUserOrThrowAsync(dto.UserId);
            var newRoles = dto.Roles.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            foreach (var role in newRoles)
                if (!await _roleManager.RoleExistsAsync(role))
                    throw new BusinessException($"'{role}' role does not exist.");

            var currentRoles = await _userManager.GetRolesAsync(user);
            var wasAdmin = currentRoles.Contains(AdminRole, StringComparer.OrdinalIgnoreCase);
            var willBeAdmin = newRoles.Contains(AdminRole, StringComparer.OrdinalIgnoreCase);

            if (wasAdmin && !willBeAdmin)
            {
                if (dto.UserId == currentUserId)
                    throw new BusinessException("You cannot remove your own admin role.");
                if (await _uow.AppUserRepository.CountUsersInRoleAsync(AdminRole) <= 1)
                    throw new BusinessException("The last admin user cannot be removed from the admin role.");
            }

            var toRemove = currentRoles.Except(newRoles, StringComparer.OrdinalIgnoreCase).ToList();
            var toAdd = newRoles.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();

            if (toRemove.Count > 0)
                ThrowIfFailed(await _userManager.RemoveFromRolesAsync(user, toRemove));
            if (toAdd.Count > 0)
                ThrowIfFailed(await _userManager.AddToRolesAsync(user, toAdd));

            await _userManager.UpdateSecurityStampAsync(user);
            await _refreshTokenManager.RevokeAllAsync(user.Id);
        }

        public async Task LockAsync(string id, DateTimeOffset? until, string currentUserId)
        {
            if (id == currentUserId)
                throw new BusinessException("You cannot lock your own account.");

            var user = await GetUserOrThrowAsync(id);

            if (until.HasValue && until <= DateTimeOffset.UtcNow)
                throw new BusinessException("The lockout end date must be in the future.");

            ThrowIfFailed(await _userManager.SetLockoutEnabledAsync(user, true));
            ThrowIfFailed(await _userManager.SetLockoutEndDateAsync(user, until ?? DateTimeOffset.MaxValue));

            await _userManager.UpdateSecurityStampAsync(user);
            await _refreshTokenManager.RevokeAllAsync(user.Id);
        }

        public async Task UnlockAsync(string id)
        {
            var user = await GetUserOrThrowAsync(id);
            ThrowIfFailed(await _userManager.SetLockoutEndDateAsync(user, null));
            ThrowIfFailed(await _userManager.ResetAccessFailedCountAsync(user));
        }

        public async Task DeleteAsync(string id, string currentUserId)
        {
            if (id == currentUserId)
                throw new BusinessException("You cannot delete your own account.");

            var user = await GetUserOrThrowAsync(id);

            if (await _userManager.IsInRoleAsync(user, AdminRole) &&
                await _uow.AppUserRepository.CountUsersInRoleAsync(AdminRole) <= 1)
                throw new BusinessException("The last admin user cannot be removed from the admin role.");

            if(await _uow.AppUserRepository.HasActiveOrdersAsync(id))
                throw new BusinessException("This user has active orders and cannot be deleted.");

            ThrowIfFailed(await _userManager.DeleteAsync(user));
        }

        private async Task<AppUser> GetUserOrThrowAsync(string id)
            => await _userManager.FindByIdAsync(id)
               ?? throw new NotFoundException("User", id);

        private static void ThrowIfFailed(IdentityResult result)
        {
            if (!result.Succeeded)
                throw new BusinessException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}