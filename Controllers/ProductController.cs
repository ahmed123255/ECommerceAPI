using ECommerceAPI.DTOs;
using ECommerceAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService service;

        public ProductController(IProductService service)
        {
            this.service = service;
        }


        //هنعمل ايندبوينت للقراءه عشان اي حد مش مسجل الدخول يقدر يخش يشوف المنتجات
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var products = await service.GetAllProducts();
            if (!products.Any())
            {
                return NotFound("مفيش منتجات");

            }
            return Ok(products);
        }

        [HttpGet("expensive")]
        [Authorize]
        public async Task<IActionResult> GetExpensive()
            => Ok(await service.GetExpensiveProducts());

        [HttpGet("category/{category}")]
        [Authorize]
        public async Task<IActionResult> GetByCategory(string category)
            => Ok(await service.GetByCategory(category));

        [HttpGet("sorted")]
        [Authorize]
        public async Task<IActionResult> GetSorted()
            => Ok(await service.GetSorted());

        [HttpGet("search")]
        [Authorize]
        public async Task<IActionResult> Search(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("اكتب اسم المنتج");

            var result = await service.Search(name);
            if (!result.Any())
                return NotFound("مفيش منتج بالاسم ده");

            return Ok(result);
        }

        [HttpGet("cheap")]
        [Authorize]
        public async Task<IActionResult> GetCheap()
            => Ok(await service.GetCheapestProducts());

        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto dto)
        {
            if (dto == null)
                return BadRequest("بيانات المنتج غلط");

            await service.AddProduct(dto);
            return Ok(dto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var success = await service.UpdateProduct(id, dto);
            if (!success)
                return NotFound("المنتج مش موجود");

            return Ok("تم التحديث");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID غلط");

            var deleted = await service.DeleteProduct(id);
            if (!deleted)
                return Conflict("مينفعش تحذف منتج موجود في أوردرات");

            return Ok("تم الحذف بنجاح");
        }
    }
}