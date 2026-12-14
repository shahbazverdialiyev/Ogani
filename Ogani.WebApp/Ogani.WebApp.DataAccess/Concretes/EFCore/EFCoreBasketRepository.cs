using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Concretes.EFCore
{
    public class EFCoreBasketRepository : IBasketRepository
    {
        private readonly OganiDbContext _context;
        public EFCoreBasketRepository(OganiDbContext context)
        {
            _context = context;
        }

        public IQueryable<BasketItem> GetUserBasketQuery(string userId)
            => _context.BasketItems.Where(b => b.UserId == userId);

        public async Task<BasketItem?> GetItemAsync(string userId, int productId)
            => await GetUserBasketQuery(userId).FirstOrDefaultAsync(b => b.ProductId == productId);

        public void AddItem(BasketItem item) => _context.BasketItems.Add(item);
        public void RemoveItem(BasketItem item) => _context.BasketItems.Remove(item);
        public async Task ClearAsync(string userId)
        {
            var items = await GetUserBasketQuery(userId).ToListAsync();
            _context.BasketItems.RemoveRange(items);
        }
    }
}
