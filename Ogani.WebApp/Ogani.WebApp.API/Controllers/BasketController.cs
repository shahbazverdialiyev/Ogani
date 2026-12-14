using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Services.Interfaces;
using System.Security.Claims;

namespace Ogani.WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _basketService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _basketService.GetBasketAsync(UserId));

        [HttpPost("{productId:int}")]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            await _basketService.AddToBasketAsync(UserId, productId, quantity);
            return NoContent();
        }

        [HttpPut("{productId:int}")]
        public async Task<IActionResult> Update(int productId, int quantity)
        {
            await _basketService.UpdateQuantityAsync(UserId, productId, quantity);
            return NoContent();
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> Remove(int productId)
        {
            await _basketService.RemoveFromBasketAsync(UserId, productId);
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            await _basketService.ClearBasketAsync(UserId);
            return NoContent();
        }
    }
}
