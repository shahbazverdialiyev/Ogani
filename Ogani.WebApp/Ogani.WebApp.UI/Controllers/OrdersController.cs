using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DTOs.Client.OrderDTO;
using Ogani.WebApp.UI.Models.Order;
using System.Security.Claims;

namespace Ogani.WebApp.UI.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        private readonly IOrderService _orderService;
        private readonly IBasketService _basketService;

        public OrdersController(IOrderService orderService, IBasketService basketService)
        {
            _orderService = orderService;
            _basketService = basketService;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _orderService.GetUserOrdersAsync(UserId));

        [HttpGet]
        public async Task<IActionResult> Details(int id) => View(await _orderService.GetOrderDetailsAsync(UserId, id));

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var basket = await _basketService.GetBasketAsync(UserId);

            if (basket.Items.Count == 0 || !basket.CanCheckout)
            {
                return RedirectToAction("Index", "Basket");
            }

            var checkoutDTO = new CheckoutDTO
            {
                FirstName = User.FindFirstValue(ClaimTypes.GivenName) ?? "",
                LastName = User.FindFirstValue(ClaimTypes.Surname) ?? "",
                Email = User.FindFirstValue(ClaimTypes.Email) ?? "",
                Phone = User.FindFirstValue(ClaimTypes.MobilePhone) ?? "",
                Country = "",
                Address = "",
                ZipCode = "",
                Note = ""
            };

            return View(new BillingDetailsVM(checkoutDTO, basket));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(BillingDetailsVM model)
        {
            try
            {
                var orderId = await _orderService.CheckoutAsync(UserId, model.Checkout);

                TempData["OrderId"] = orderId;
                return RedirectToAction(nameof(Success));
            }
            catch (BusinessValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError($"{nameof(BillingDetailsVM.Checkout)}.{error.PropertyName}", error.ErrorMessage);
                }
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            var basket = await _basketService.GetBasketAsync(UserId);
            if (basket.Items.Count == 0)
            {
                return RedirectToAction("Index", "Basket");
            }

            return View(new BillingDetailsVM(model.Checkout, basket));
        }

        [HttpGet]
        public IActionResult Success()
        {
            if (TempData["OrderId"] is not int orderId)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(orderId);
        }
    }
}