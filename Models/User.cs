using System.ComponentModel.DataAnnotations;

namespace SafeVaultAspNet.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, RegularExpression(@"^[a-zA-Z0-9]+$")]
        public string Username { get; set; }

        [Required, MinLength(6)]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // "User" or "Admin"
    }
}
