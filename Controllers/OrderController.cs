using ECommerceAPI.DTOs;
using ECommerceAPI.Interfaces.IOrderService;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using static ECommerceAPI.enums.OrderStatusClass;

namespace ECommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]


    public class OrderController : ControllerBase
    {
        private readonly IOrderService service;

        public OrderController(IOrderService service)
        {
            this.service = service;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("{orderId}/total")]
        [Authorize]
        public IActionResult CalculateTotalProducts(int orderId)
        {
            var total = service.CalculateTotalProducts(orderId);
            return Ok(total);
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateOrder([FromBody] CreateOrderDto OrderDTO)
        {
            try
            {
                var order = service.CreateOrder(GetUserId(), OrderDTO);
                return Ok(order);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetOrders()
        {
            var orders = service.GetOrdersDto();
            return Ok(orders);
        }

        [HttpPost("{orderId}/add-product")]
        [Authorize]
        public IActionResult AddProduct(int orderId, [FromQuery] int productId, [FromQuery] int quantity = 1)
        {
            try
            {
                service.AddProductToOrder(orderId, productId, quantity);
                return Ok("Product Added");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("my_orders")]
        [Authorize]
        public IActionResult GetMyProducts()
        {
            var orders = service.GetOrdersDtoByUser(GetUserId());
            return Ok(orders);
        }

        [HttpPut("{orderId}/status")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateStatus(int orderId, [FromQuery] OrderStatus status)
        {
            var success = service.UpdateOrderStatus(orderId, status);
            if (!success)
                return NotFound("الأوردر مش موجود");

            return Ok("تم تحديث الحالة");
        }
    }
}
