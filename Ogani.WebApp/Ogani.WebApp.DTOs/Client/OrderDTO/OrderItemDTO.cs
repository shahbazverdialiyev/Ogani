namespace Ogani.WebApp.DTOs.Client.OrderDTO
{
    public class OrderItemDTO
    {
        public int ProductId { get; init; }
        public string ProductName { get; init; } = null!;
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
