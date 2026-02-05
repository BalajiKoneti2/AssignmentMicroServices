using Microsoft.AspNetCore.Mvc;
using Orders.Webapi.Models;

namespace Orders.Webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly Services.IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;
        public OrdersController(Services.IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all orders.{Message} ", ex.Message);
                return StatusCode(500, ex.Message);
            }           
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    return NotFound();
                }
                return Ok(order);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting order by ID. {Message} ", ex.Message);
                return StatusCode(500, ex.Message);
            }            
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestModel orderModel)
        {
            try
            {
                if (orderModel == null)
                {
                    return BadRequest();
                }

                var orderId = await _orderService.CreateOrderAsync(orderModel);
                return CreatedAtAction(nameof(GetOrderById), new { id = orderId }, orderModel);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new order. {Message} ", ex.Message);
                return StatusCode(500, ex.Message);
            }            
        }
    }

}
