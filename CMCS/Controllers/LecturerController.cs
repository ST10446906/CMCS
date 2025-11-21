using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CMCS.Controllers
{
    public class LecturerController : Controller
    {
        private readonly IConfiguration _configuration;

        public LecturerController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Home");
            }

            var claims = GetUserClaims(int.Parse(userId));
            return View(claims);
        }

        private List<ClaimViewModel> GetUserClaims(int userId)
        {
            var claims = new List<ClaimViewModel>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                    SELECT ClaimId, Month, Year, TotalHours, TotalAmount, Status, SubmissionDate, Notes 
                    FROM Claims 
                    WHERE UserId = @UserId 
                    ORDER BY SubmissionDate DESC";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            claims.Add(new ClaimViewModel
                            {
                                ClaimId = reader.GetInt32("ClaimId"),
                                Month = reader.GetInt32("Month"),
                                Year = reader.GetInt32("Year"),
                                TotalHours = reader.GetDecimal("TotalHours"),
                                TotalAmount = reader.GetDecimal("TotalAmount"),
                                Status = reader.GetString("Status"),
                                SubmissionDate = reader.GetDateTime("SubmissionDate"),
                                Notes = reader.IsDBNull("Notes") ? "" : reader.GetString("Notes")
                            });
                        }
                    }
                }
            }

            return claims;
        }
    }

    public class ClaimViewModel
    {
        public int ClaimId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal TotalHours { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Notes { get; set; }
    }
}