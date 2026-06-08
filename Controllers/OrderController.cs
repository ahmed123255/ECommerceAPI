using ECommerceAPI.Interfaces.IOrderService;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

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

        [HttpGet("{orderId}/total")]
        [Authorize]
        public IActionResult CalculateTotalProducts(int orderId)
        {
            var total = service.CalculateTotalProducts(orderId);
            return Ok(total);
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateOrder()
        {
            service.CreateOrder();
            return Ok("Order created");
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
        public IActionResult AddProduct(int orderId, [FromQuery] int productId)
        {
            service.AddProductToOrder(orderId, productId);
            return Ok("Product Added");
        }
    }
}
