using System.ComponentModel.DataAnnotations;

namespace SafeVaultAspNet.Models
{
    public class Record
    {
        public int Id { get; set; }

        [Required]
        public string Owner { get; set; }  // Username of the record owner

        [Required, MaxLength(500)]
        public string Data { get; set; }   // Sensitive data stored securely
    }
}
