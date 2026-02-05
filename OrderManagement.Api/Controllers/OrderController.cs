using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;

namespace OrderManagementSystemApi.Api.Controllers
{
    namespace OrderManagement.Api.Controllers
    {
        [Authorize(Policy = "ManagerOnly")]
        [ApiController]
        [Route("api/[controller]")]
        public class OrderController : ControllerBase
        {
            private readonly IOrderService _orderService;

            public OrderController(IOrderService orderService)
            {
                _orderService = orderService;
            }

            /// <summary>
            /// Place a new order (Customer).
            /// </summary>
            
            [HttpPost]
            [ProducesResponseType(typeof(OrderDto), 201)]
            [ProducesResponseType(400)]
            public async Task<IActionResult> PlaceOrder([FromBody] OrderDto orderDto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _orderService.PlaceOrderAsync(orderDto);
                return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
            }

            /// <summary>
            /// Get order details by ID.
            /// </summary>
            [HttpGet("{id}")]
            [ProducesResponseType(typeof(OrderDto), 200)]
            [ProducesResponseType(404)]
            public async Task<IActionResult> GetOrderById(int id)
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null) return NotFound();

                return Ok(order);
            }

            /// <summary>
            /// Get all orders (Admin).
            /// </summary>
            [HttpGet]
            [ProducesResponseType(typeof(IEnumerable<OrderDto>), 200)]
            public async Task<IActionResult> GetAllOrders([FromQuery] string? status, [FromQuery] DateTime? date, [FromQuery] int? customerId)
            {
                var orders = await _orderService.GetOrdersAsync(status, date, customerId);
                return Ok(orders);
            }

            /// <summary>
            /// Update order status (Admin).
            /// </summary>
            [HttpPatch("{id}/status")]
            [ProducesResponseType(200)]
            [ProducesResponseType(404)]
            public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string status)
            {
                var updated = await _orderService.UpdateOrderStatusAsync(id, status);
                if (!updated) return NotFound();

                return Ok(new { Message = "Order status updated successfully" });
            }

            /// <summary>
            /// Cancel an order (Customer/Admin).
            /// </summary>
            [HttpPatch("{id}/cancel")]
            [ProducesResponseType(200)]
            [ProducesResponseType(404)]
            public async Task<IActionResult> CancelOrder(int id)
            {
                var cancelled = await _orderService.CancelOrderAsync(id);
                if (!cancelled) return NotFound();

                return Ok(new { Message = "Order cancelled and inventory updated" });
            }

            /// <summary>
            /// Track order status (Customer).
            /// </summary>
            [HttpGet("{id}/tracking")]
            [ProducesResponseType(typeof(OrderTrackingDto), 200)]
            [ProducesResponseType(404)]
            public async Task<IActionResult> TrackOrder(int id)
            {
                var tracking = await _orderService.GetOrderTrackingAsync(id);
                if (tracking == null) return NotFound();

                return Ok(tracking);
            }
        }
    }

}
