using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.Client.BasketDTO
{
    public class BasketDTO
    {
        public IReadOnlyCollection<BasketItemDTO> Items { get; init; } = [];
        public int TotalQuantity => Items.Sum(i => i.Quantity);
        public decimal TotalPrice => Items.Where(i => i.IsPurchasable).Sum(i => i.LineTotal);
        public decimal TotalDiscount => Items.Where(i => i.IsPurchasable).Sum(i => (i.Price - i.DiscountedPrice) * i.Quantity);
        public bool CanCheckout => Items.Count > 0 && Items.Any(i => i.IsPurchasable);
    }
}
