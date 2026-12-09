using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Interfaces
{
    public interface IWishlistRepository
    {
        IQueryable<Product> GetWishlistQuery(string userId);
        Task<List<Product>> GetWishlistProductsAsync(string userId);
        Task<bool> IsProductInWishlistAsync(string userId, int productId);
        Task AddToWishlistAsync(string userId, int productId);
        Task RemoveFromWishlistAsync(string userId, int productId);
    }
}
