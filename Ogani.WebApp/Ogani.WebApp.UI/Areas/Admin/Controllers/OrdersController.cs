using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;

namespace Ogani.WebApp.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly IUserService _userService;
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        public async Task<IActionResult> Index(string userId)
        {
            try
            {
                var user = await _userService.GetByIdAsync(userId);

                ViewBag.UserId = user.Id;
                ViewBag.UserName = user.UserName;
                ViewBag.UserEmail = user.Email;

                return View(await _orderService.GetUserOrdersAsync(userId));
            }
            catch (NotFoundException ex)
            {
                TempData["NotifyError"] = ex.Message;
                return RedirectToAction("Details", "User", new { id = userId });
            }
        }
    }
}
