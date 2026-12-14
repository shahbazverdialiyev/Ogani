using Ogani.WebApp.DTOs.Client.BasketDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IBasketService
    {
        Task<BasketDTO> GetBasketAsync(string userId);
        Task AddToBasketAsync(string userId, int productId, int quantity = 1);
        Task UpdateQuantityAsync(string userId, int productId, int quantity);
        Task RemoveFromBasketAsync(string userId, int productId);
        Task ClearBasketAsync(string userId);
    }
}
