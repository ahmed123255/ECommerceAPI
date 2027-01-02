using static ECommerceAPI.enums.UserRoleClass;

namespace ECommerceAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        // Admin is 0, so without this default a user saved without a role would be an admin.
        public UserRole Role { get; set; } = UserRole.Customer;
    }
}
