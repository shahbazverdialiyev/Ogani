using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DTOs.Client.OrderDTO;
using System.Security.Claims;

namespace Ogani.WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
            => Ok(await _orderService.GetUserOrdersAsync(UserId));

        [HttpGet("{Id:int}")]
        public async Task<IActionResult> GetOrder(int Id)
            => Ok(await _orderService.GetOrderDetailsAsync(UserId, Id));

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDTO request)
        {
            try
            {
                var orderId = await _orderService.CheckoutAsync(UserId, request);
                return Ok(new { orderId });
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new { Errors = ex.Errors });
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
