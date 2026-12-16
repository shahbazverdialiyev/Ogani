using Ogani.WebApp.Entities.Enums;

namespace Ogani.WebApp.DTOs.Client.OrderDTO
{
    public class OrderListItemDTO
    {
        public int Id { get; init; }
        public string FullName { get; init; } = null!;
        public DateTime CreatedDate { get; init; }
        public int ItemCount { get; init; }
        public OrderStatus OrderStatus { get; init; }
        public decimal TotalAmount { get; init; }
    }
}
