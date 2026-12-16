using Ogani.WebApp.DTOs.Client.BasketDTO;
using Ogani.WebApp.DTOs.Client.OrderDTO;

namespace Ogani.WebApp.UI.Models.Order
{
    public record BillingDetailsVM(CheckoutDTO Checkout, BasketDTO Basket);
}
