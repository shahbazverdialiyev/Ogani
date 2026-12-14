using Ogani.WebApp.DTOs.Client.ProductDTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.Client.BasketDTO
{
    public class BasketItemDTO:ProductCardDTO
    {
        public int Quantity { get; init; }
        public int StockQuantity { get; init; }
        public bool IsAvailable { get; init; }
        public bool IsActive { get; init; }
        public bool IsPurchasable => IsAvailable && StockQuantity > 0 && Quantity <= StockQuantity;
        public decimal LineTotal => DiscountedPrice * Quantity;
    }
}
