using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Services.Interfaces;
using System.Security.Claims;

namespace Ogani.WebApp.UI.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly IWishlistService _wishlistService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<IActionResult> Index()
        {
            var wishlist = await _wishlistService.GetWishlistAsync(UserId);
            return View(wishlist);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId)
        {
            await _wishlistService.AddToWishlistAsync(UserId, productId);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int productId)
        {
            await _wishlistService.RemoveFromWishlistAsync(UserId, productId);
            return Ok();
        }
    }
}
