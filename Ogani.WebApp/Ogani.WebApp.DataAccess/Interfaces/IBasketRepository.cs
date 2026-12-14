using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Interfaces
{
    public interface IBasketRepository
    {
        IQueryable<BasketItem> GetUserBasketQuery(string userId);
        Task<BasketItem?> GetItemAsync(string userId, int productId);
        void AddItem(BasketItem item);
        void RemoveItem(BasketItem item);
        Task ClearAsync(string userId);
    }
}
