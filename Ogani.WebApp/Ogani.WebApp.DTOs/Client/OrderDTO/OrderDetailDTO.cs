namespace Ogani.WebApp.DTOs.Client.OrderDTO
{
    public class OrderDetailDTO:OrderListItemDTO
    {
        public string Phone { get; init; } = null!;
        public string Email { get; init; } = null!;
        public string Country { get; init; } = null!;
        public string Address { get; init; } = null!;
        public string ZipCode { get; init; } = null!;
        public string? Note { get; init; }
        public IReadOnlyCollection<OrderItemDTO> Items { get; init; } = null!;
    }
}
