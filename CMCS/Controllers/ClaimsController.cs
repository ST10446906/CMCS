using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace CMCS.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly IConfiguration _configuration;

        public ClaimsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Claims/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Claims/Create
        [HttpPost]
        public IActionResult Create(int Month, int Year, decimal TotalHours, string Notes)
        {
            try
            {
                // Get current user from session
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["ErrorMessage"] = "Please login first";
                    return RedirectToAction("Index", "Home");
                }

                // Get user's hourly rate
                decimal hourlyRate = GetUserHourlyRate(int.Parse(userId));
                decimal totalAmount = TotalHours * hourlyRate;

                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO Claims (UserId, Month, Year, TotalHours, TotalAmount, Status, Notes) 
                        VALUES (@UserId, @Month, @Year, @TotalHours, @TotalAmount, 'Submitted', @Notes)";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", int.Parse(userId));
                        command.Parameters.AddWithValue("@Month", Month);
                        command.Parameters.AddWithValue("@Year", Year);
                        command.Parameters.AddWithValue("@TotalHours", TotalHours);
                        command.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        command.Parameters.AddWithValue("@Notes", Notes ?? "");

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            TempData["SuccessMessage"] = "Claim submitted successfully!";
                            return RedirectToAction("Index", "Lecturer");
                        }
                    }
                }

                ViewBag.Error = "Failed to submit claim";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error submitting claim: " + ex.Message;
                return View();
            }
        }

        private decimal GetUserHourlyRate(int userId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT HourlyRate FROM Users WHERE UserId = @UserId";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    var result = command.ExecuteScalar();
                    return result != null ? Convert.ToDecimal(result) : 312.50m; // Default rate
                }
            }
        }
    }
}