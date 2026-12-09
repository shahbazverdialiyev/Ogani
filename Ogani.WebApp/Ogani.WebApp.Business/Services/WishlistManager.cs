using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DataAccess.UnitOfWork;
using Ogani.WebApp.DTOs.Client.ProductDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services
{
    public class WishlistManager : IWishlistService
    {
        private readonly IUoW _uoW;

        public WishlistManager(IUoW uoW)
        {
            _uoW = uoW;
        }

        public async Task<IReadOnlyCollection<ProductCardDTO>> GetWishlistAsync(string userId)
        {
            return await _uoW.WishlistRepository.GetWishlistQuery(userId).Select(p => new ProductCardDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category!.Name,
                IsInWishlist = true,

                DiscountPercentage = p.Discounts.Where(d => d.Status &&
                                                       d.StartDate <= DateTime.UtcNow &&
                                                       d.EndDate >= DateTime.UtcNow)
                                            .Max(d => (decimal?)d.DiscountPercentage) ?? 0
            }).ToListAsync();
        }

        public async Task<bool> IsProductInWishlistAsync(string userId, int productId)
            => await _uoW.WishlistRepository.IsProductInWishlistAsync(userId, productId);

        public async Task AddToWishlistAsync(string userId, int productId)
        {
            await _uoW.WishlistRepository.AddToWishlistAsync(userId, productId);
            await _uoW.SaveChangesAsync();
        }

        public async Task RemoveFromWishlistAsync(string userId, int productId)
        {
            await _uoW.WishlistRepository.RemoveFromWishlistAsync(userId, productId);
            await _uoW.SaveChangesAsync();
        }
    }
}
