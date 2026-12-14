using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using System.Security.Claims;

namespace Ogani.WebApp.UI.Controllers
{
    [Authorize]
    public class BasketController : Controller
    {
        private readonly IBasketService _basketService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        public async Task<IActionResult> Index() => View(await _basketService.GetBasketAsync(UserId));

        public async Task<IActionResult> Add(int productId, int quantity = 1)
            => await ExecuteAsync(() => _basketService.AddToBasketAsync(UserId, productId, quantity));

        public async Task<IActionResult> Remove(int productId)
            => await ExecuteAsync(() => _basketService.RemoveFromBasketAsync(UserId, productId));

        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
            => await ExecuteAsync(() => _basketService.UpdateQuantityAsync(UserId, productId, quantity));

        private async Task<IActionResult> ExecuteAsync(Func<Task> action)
        {
            try
            {
                await action();
                return Ok();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
