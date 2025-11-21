using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class User
    {
        internal string LastName;

        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; } // Store hashed passwords, not plain text!

        [Required]
        public string Role { get; set; }

        public decimal HourlyRate { get; set; }

        public List<Claim> Claims { get; set; } = new List<Claim>();

        // Add registration date if you want
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}