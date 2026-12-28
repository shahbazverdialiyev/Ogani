using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DTOs.AppUserDTO;
using System.Security.Claims;

namespace Ogani.WebApp.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> Index(AppUserFilterDTO filter)
        {
            if (filter == null)
                filter = new AppUserFilterDTO();

            if (filter.Page <= 0)
                filter.Page = 1;

            if (filter.PageSize <= 0)
                filter.PageSize = 10;

            filter.ExcludeUserId = CurrentUserId;

            ViewBag.CurrentUser = await _userService.GetByIdAsync(CurrentUserId);
            ViewBag.AllRoles = await _userService.GetAllRolesAsync();

            return View(await _userService.GetPagedAsync(filter));
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            try
            {
                return View(await _userService.GetByIdAsync(id));
            }
            catch (BusinessException ex)
            {
                TempData["NotifyError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditRoles(string id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                var dto = new UpdateUserRolesDTO
                {
                    UserId = user.Id,
                    Roles = user.Roles
                };

                ViewBag.UserEmail = user.Email;
                ViewBag.UserName = user.UserName;
                ViewBag.AllRoles = await _userService.GetAllRolesAsync();

                return View(dto);
            }
            catch (BusinessException ex)
            {
                TempData["NotifyError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoles(UpdateUserRolesDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _userService.UpdateRolesAsync(dto, CurrentUserId);
                TempData["NotifySuccess"] = "User roles updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(dto);
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(string id)
        {
            try
            {
                await _userService.LockAsync(id, null, CurrentUserId);
                TempData["NotifySuccess"] = "User locked successfully.";
            }
            catch (BusinessException ex)
            {
                TempData["NotifyError"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string id)
        {
            try
            {
                await _userService.UnlockAsync(id);
                TempData["NotifySuccess"] = "User unlocked successfully.";
            }
            catch (BusinessException ex)
            {
                TempData["NotifyError"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _userService.DeleteAsync(id, CurrentUserId);
                TempData["NotifySuccess"] = "User deleted successfully.";
            }
            catch (BusinessException ex)
            {
                TempData["NotifyError"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}