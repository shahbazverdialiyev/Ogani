using Ogani.WebApp.DTOs.Client.OrderDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IReadOnlyCollection<OrderListItemDTO>> GetUserOrdersAsync(string userId);
        Task<OrderDetailDTO> GetOrderDetailsAsync(string userId, int orderId);
        Task<int> CheckoutAsync(string userId, CheckoutDTO checkoutDTO);
    }
}
