using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities;

namespace Ogani.WebApp.DataAccess.Concretes.EFCore
{
    public class EFCoreWishlistRepository : IWishlistRepository
    {
        private readonly OganiDbContext _context;

        public EFCoreWishlistRepository(OganiDbContext context)
        {
            _context = context;
        }

        public IQueryable<Product> GetWishlistQuery(string userId)
        {
            return _context.Products
                .Where(p => p.WishlistedByUsers.Any(u => u.Id == userId))
                .AsNoTracking();
        }

        public async Task<List<Product>> GetWishlistProductsAsync(string userId)
        {
            return await _context.Products
                .Where(p => p.WishlistedByUsers.Any(u => u.Id == userId))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> IsProductInWishlistAsync(string userId, int productId)
        {
            return await _context.Products
                .AnyAsync(p => p.Id == productId && p.WishlistedByUsers.Any(u => u.Id == userId));
        }

        public async Task AddToWishlistAsync(string userId, int productId)
        {
            var user = await _context.Users
                .Include(u => u.WishlistProducts.Where(p => p.Id == productId))
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null || user.WishlistProducts.Any())
                return;

            var product = await _context.Products.FindAsync(productId);
            if (product is not null)
                user.WishlistProducts.Add(product);
        }

        public async Task RemoveFromWishlistAsync(string userId, int productId)
        {
            var user = await _context.Users
                .Include(u => u.WishlistProducts.Where(p => p.Id == productId))
                .FirstOrDefaultAsync(u => u.Id == userId);

            var product = user?.WishlistProducts.FirstOrDefault();
            if (product is not null)
                user!.WishlistProducts.Remove(product);
        }
    }
}
