using Ogani.WebApp.DTOs.Client.ProductDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IWishlistService
    {
        Task<IReadOnlyCollection<ProductCardDTO>> GetWishlistAsync(string userId);
        Task<bool> IsProductInWishlistAsync(string userId, int productId);
        Task AddToWishlistAsync(string userId, int productId);
        Task RemoveFromWishlistAsync(string userId, int productId);
    }
}
