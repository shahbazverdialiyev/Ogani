using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Services.Interfaces;
using System.Security.Claims;

namespace Ogani.WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _wishlistService.GetWishlistAsync(UserId));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var exists = await _wishlistService.IsProductInWishlistAsync(UserId, id);
            return exists ? NoContent() : NotFound();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Add(int id)
        {
            await _wishlistService.AddToWishlistAsync(UserId, id);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remove(int id)
        {
            await _wishlistService.RemoveFromWishlistAsync(UserId, id);
            return NoContent();
        }
    }
}
