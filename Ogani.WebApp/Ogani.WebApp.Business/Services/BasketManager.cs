using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DataAccess.UnitOfWork;
using Ogani.WebApp.DTOs.Client.BasketDTO;
using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services
{
    public class BasketManager : IBasketService
    {
        private readonly IUoW _uow;

        public BasketManager(IUoW uow)
        {
            _uow = uow;
        }

        public async Task<BasketDTO> GetBasketAsync(string userId)
        {
            var items = await _uow.BasketRepository.GetUserBasketQuery(userId)
                .OrderBy(b => b.CreatedDate)
                .Select(b => new BasketItemDTO
                {
                    Id = b.ProductId,
                    Quantity = b.Quantity,
                    IsActive = b.Product.Status,
                    IsAvailable = b.Product.Status && b.Product.IsAvailable,

                    Name = b.Product.Status ? b.Product.Name : "",
                    ImageUrl = b.Product.Status ? b.Product.ImageUrl : null,
                    Price = b.Product.Status ? b.Product.Price : 0,
                    StockQuantity = b.Product.Status ? b.Product.Quantity : 0,

                    DiscountPercentage = b.Product.Status
                    ? b.Product.Discounts.Where(d => d.Status &&
                                         d.StartDate <= DateTime.UtcNow &&
                                         d.EndDate >= DateTime.UtcNow)
                             .Max(d => (decimal?)d.DiscountPercentage) ?? 0 
                    : 0
                })
                .ToListAsync();

            return new BasketDTO { Items = items };
        }

        public async Task AddToBasketAsync(string userId, int productId, int quantity = 1)
        {
            if (quantity < 1)
                throw new BusinessException("Quantity must be at least 1.");

            var item = await _uow.BasketRepository.GetItemAsync(userId, productId);
            int newQuantity = (item?.Quantity ?? 0) + quantity;

            await EnsureAvailableAsync(productId, newQuantity, item?.Quantity);

            if (item is null)
                _uow.BasketRepository.AddItem(new BasketItem { UserId = userId, ProductId = productId, Quantity = newQuantity });
            else
                item.Quantity = newQuantity;

            await _uow.SaveChangesAsync();
        }

        public async Task UpdateQuantityAsync(string userId, int productId, int quantity)
        {
            if (quantity < 1)
                throw new BusinessException("Quantity must be at least 1.");

            var item = await _uow.BasketRepository.GetItemAsync(userId, productId)
                ?? throw new NotFoundException(nameof(BasketItem), productId);

            await EnsureAvailableAsync(productId, quantity);

            item.Quantity = quantity;
            await _uow.SaveChangesAsync();
        }

        public async Task RemoveFromBasketAsync(string userId, int productId)
        {
            var item = await _uow.BasketRepository.GetItemAsync(userId, productId);
            if (item is null)
                return;

            _uow.BasketRepository.RemoveItem(item);
            await _uow.SaveChangesAsync();
        }

        public async Task ClearBasketAsync(string userId)
        {
            await _uow.BasketRepository.ClearAsync(userId);
            await _uow.SaveChangesAsync();
        }

        private async Task EnsureAvailableAsync(int productId, int totalQuantity, int? alreadyInBasket = null)
        {
            var product = await _uow.ProductRepository.GetQuery()
                .Where(p => p.Id == productId && p.Status)
                .Select(p => new { p.Quantity, p.IsAvailable })
                .FirstOrDefaultAsync()
                ?? throw new NotFoundException(nameof(Product), productId);

            if (!product.IsAvailable)
                throw new BusinessException("This product is currently unavailable.");

            if (product.Quantity < 1)
                throw new BusinessException("This product is out of stock.");

            if (totalQuantity <= product.Quantity)
                return;

            if (alreadyInBasket is null or 0)
                throw new BusinessException($"Only {product.Quantity} are in stock.");

            if (alreadyInBasket > product.Quantity)
                throw new BusinessException($"Your basket has {alreadyInBasket}, but only {product.Quantity} are in stock. Please reduce the quantity.");

            int canAdd = product.Quantity - alreadyInBasket.Value;
            throw new BusinessException(canAdd == 0
                ? $"You already have all {product.Quantity} available items in your basket."
                : $"Only {canAdd} more can be added (in stock: {product.Quantity}).");
        }
    }
}
