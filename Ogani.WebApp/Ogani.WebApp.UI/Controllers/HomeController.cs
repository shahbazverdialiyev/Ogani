using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.UI.Models.Home;
using System.Security.Claims;

namespace Ogani.WebApp.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private string? UserId=> User.FindFirstValue(ClaimTypes.NameIdentifier);

        public HomeController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            HomeVM model = new()
            {
                Categories = await _categoryService.GetCategoriesForUIAsync(),
                FeaturedProducts = await _productService.GetFeaturedProductsAsync(UserId),
                LatestProducts = await _productService.GetLatestProductsAsync(UserId)
            };

            return View(model);
        }
    }
}
