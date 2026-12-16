using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Concretes.EFCore
{
    public class EFCoreProductRepository : EFCoreRepository<Product, int>, IProductRepository
    {
        public EFCoreProductRepository(OganiDbContext context) : base(context) { }

        public override async Task<Product?> GetByIdAsync(int id, bool tracking = false)
        {
            IQueryable<Product> query = Table.Include(p => p.Category)
                                             .Include(p => p.Discounts);

            return tracking
                 ? await query.FirstOrDefaultAsync(p => p.Id.Equals(id))
                 : await query.AsNoTracking()
                              .FirstOrDefaultAsync(p => p.Id.Equals(id));
        }

        public override async Task<List<Product>> GetAllAsync(bool tracking = false)
        {
            IQueryable<Product> query = Table.Include(p => p.Category);

            return tracking
                ? await query.ToListAsync()
                : await query.AsNoTracking().ToListAsync();
        }

        public override async Task<Product?> GetForUpdateAsync(int id)
        {
            return await Table.Include(p => p.Category)
                              .Include(p => p.Discounts)
                              .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetAvailableProductsAsync()
        {
            return await Table.Where(p => p.IsAvailable)
                              .AsNoTracking()
                              .ToListAsync();
        }

        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            return await Table.Where(p => p.IsFeatured)
                              .AsNoTracking()
                              .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId, bool tracking = false)
        {
            IQueryable<Product> query = Table.Where(p => p.CategoryId == categoryId).Include(p => p.Category);

            return tracking
                ? await query.ToListAsync()
                : await query.AsNoTracking()
                             .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByDiscountIdAsync(int discountId, bool tracking = false)
        {
            IQueryable<Product> query = Table.Where(p => p.Discounts.Any(d => d.Id == discountId));

            return tracking
                ? await query.ToListAsync()
                : await query.AsNoTracking()
                             .ToListAsync();
        }

        public async Task<List<Product>> GetProductsWithCategoryAsync()
        {
            return await Table.Include(p => p.Category)
                              .AsNoTracking()
                              .ToListAsync();
        }

        public async Task<Product?> GetProductDetailsAsync(int id)
        {
            return await Table.Include(p => p.Category)
                              .Include(p => p.Discounts)
                              .AsNoTracking()
                              .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Product>();

            keyword = keyword.Trim();

            return await Table.Where(p => EF.Functions.Like(p.Name, $"%{keyword}%"))
                              .AsNoTracking()
                              .ToListAsync();
        }

        public async Task<bool> TryDecreaseStockAsync(int productId, int quantity)
        {
            int affected = await Table.Where(p => p.Id == productId && p.Status && p.IsAvailable && p.Quantity >= quantity)
                                      .ExecuteUpdateAsync(p => p.SetProperty(p => p.Quantity, p => p.Quantity - quantity));

            return affected == 1;
        }
    }
}
