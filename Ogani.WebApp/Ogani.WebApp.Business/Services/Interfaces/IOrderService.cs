using Ogani.WebApp.DTOs.Client.OrderDTO;
using Ogani.WebApp.DTOs.OrderDTO;
using Ogani.WebApp.Entities.Enums;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDetailReadDTO> GetDetailAsync(int id);
        Task UpdateStatusAsync(int id, OrderStatus newStatus);
        Task<IReadOnlyCollection<OrderListItemDTO>> GetUserOrdersAsync(string userId);
        Task<OrderDetailDTO> GetOrderDetailsAsync(string userId, int orderId);
        Task<int> CheckoutAsync(string userId, CheckoutDTO checkoutDTO);
    }
}
