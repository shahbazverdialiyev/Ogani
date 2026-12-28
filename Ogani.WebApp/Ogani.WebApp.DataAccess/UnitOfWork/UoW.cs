using Ogani.WebApp.DataAccess.Concretes.EFCore;
using Ogani.WebApp.DataAccess.Contexts;
using Ogani.WebApp.DataAccess.Interfaces;
using Ogani.WebApp.Entities;

namespace Ogani.WebApp.DataAccess.UnitOfWork
{
    public class UoW : IUoW
    {
        protected readonly OganiDbContext _context;

        public UoW(OganiDbContext context)
        {
            _context = context;
        }

        public IRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>
            where TKey : notnull
            => new EFCoreRepository<TEntity, TKey>(_context);

        public IProductRepository ProductRepository => new EFCoreProductRepository(_context);
        public ICategoryRepository CategoryRepository => new EFCoreCategoryRepository(_context);
        public IHeroRepository HeroRepository => new EFCoreHeroRepository(_context);
        public IDiscountRepository DiscountRepository => new EFCoreDiscountRepository(_context);
        public IContactRepository ContactRepository => new EFCoreContactRepository(_context);
        public ISocialLinkRepository SocialLinkRepository => new EFCoreSocialLinkRepository(_context);
        public IUsefulLinkRepository UsefulLinkRepository => new EFCoreUsefulLinkRepository(_context);
        public IRefreshTokenRepository RefreshTokenRepository => new EFCoreRefreshTokenRepository(_context);
        public IWishlistRepository WishlistRepository => new EFCoreWishlistRepository(_context);
        public IBasketRepository BasketRepository => new EFCoreBasketRepository(_context);
        public IOrderRepository OrderRepository => new EFCoreOrderRepository(_context);
        public IAppUserRepository AppUserRepository => new AppUserRepository(_context);

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var result = await operation();
                await transaction.CommitAsync();
                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation)
            => await ExecuteInTransactionAsync<object?>(async () =>
            {
                await operation();
                return null;
            });

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
