using Microsoft.AspNetCore.Mvc;
using RightWheel.Application.DTO.Request;
using RightWheel.Application.Services;
using RightWheel.Domain.Models;

namespace RightWheel.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders([FromQuery] OrdersQuery ordersQuery)
        {
            var (items, total) = await _orderService.GetAllOrdersAsync(ordersQuery);
            return Ok(new {items, total });
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderRequest request, CancellationToken ct)
        {
            var id = await _orderService.CreateOrderAsync(request, ct);
            return Created(string.Empty, new { id });
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> CancelOrder(long id, CancellationToken ct)
        {
            await _orderService.CancelOrderAsync(id, ct);
            return NoContent();
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> ChangeOrderStatus(long id, CancellationToken ct, Status status)
        {
            await _orderService.ChangeOrderStatus(id, ct, status);
            return NoContent();
        }
    }
}
