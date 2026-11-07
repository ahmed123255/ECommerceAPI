using ECommerceAPI.DTOs;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            var success = _authService.Register(dto);
            if (!success)
            {
                return BadRequest("الإيميل مستخدم بالفعل");
            }


            return Ok("تم التسجيل بنجاح");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var token = _authService.Login(dto);
            if (token == null)
            {
                return Unauthorized("إيميل أو باسورد غلط");
            }

            return Ok(new { Token = token });

            /*  يدور على المستخدم في DB
            يقارن الباسورد           
           لو صح يطلع  JWT Token */
        }
    }
}
