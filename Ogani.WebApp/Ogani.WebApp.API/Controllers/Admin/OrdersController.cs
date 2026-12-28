using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.Entities.Enums;

namespace Ogani.WebApp.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public OrdersController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        [HttpGet("orders/{userId:string}")]
        public async Task<IActionResult> GetOrdersByUserId(string userId)
        {
            var orders = await _orderService.GetUserOrdersAsync(userId);
            return Ok(orders);
        }

        [HttpGet("{id: int}")]
        public async Task<IActionResult> GetOrderDetails(int id)
            => Ok(await _orderService.GetDetailAsync(id));

        [HttpPost("{id:int}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id,[FromBody] OrderStatus status)
        {
            await _orderService.UpdateStatusAsync(id, status);
            return NoContent();
        }
    }
}
