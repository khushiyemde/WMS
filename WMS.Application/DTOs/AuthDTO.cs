using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace WMS.Application.DTOs
{
    public class LoginDTO
    {
        [Required] public string Username { get; set; }
        [Required] public string Password { get; set; }
    }

    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public int UserId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime Expiry { get; set; }
    }

    public class RegisterDTO
    {
        [Required]
        [MaxLength(50)]
        [SwaggerSchema(Description = "Unique username for login")]
        public string Username { get; set; }

        [Required]
        [MinLength(6)]
        [SwaggerSchema(Description = "Password (min 6 characters)")]
        public string Password { get; set; }

        [Required]
        [SwaggerSchema(Description = "1 = Admin, 2 = Manager, 3 = Employee")]
        public int RoleId { get; set; }

        [SwaggerSchema(Description = "Link to existing employee. Leave null for standalone admin accounts.")]
        public int? EmployeeId { get; set; }
    }
}