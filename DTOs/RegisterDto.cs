using System.ComponentModel.DataAnnotations;
using ECommerceAPI.Data;

namespace ECommerceAPI.DTOs
{
    public class RegisterDto
    {
        [StringLength(Limits.Username)]
        public string Username { get; set; }
        [StringLength(Limits.Email)]
        public string Email { get; set; }
        public string Password { get; set; } 
    }
}