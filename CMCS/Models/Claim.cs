using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace CMCS.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }
        public int UserId { get; set; }

        [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
        public int Month { get; set; }

        [Range(2020, 2030, ErrorMessage = "Year must be valid")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Total hours is required")]
        [Range(0.5, 200, ErrorMessage = "Hours must be between 0.5 and 200")]
        public decimal TotalHours { get; set; }

        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Submitted";
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
        public string Notes { get; set; }

        public User User { get; set; }
        public List<Document> Documents { get; set; } = new List<Document>();
    }
}