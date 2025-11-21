using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CMCS.Models;
using System.Security.Cryptography;
using System.Text;

namespace CMCS.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        public IActionResult Register(string FirstName, string LastName, string Email, string Role, string HourlyRate, string Password)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) ||
                    string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Role) ||
                    string.IsNullOrEmpty(Password))
                {
                    ViewBag.Error = "Please fill all required fields";
                    return View();
                }

                // Check if passwords match
                var confirmPassword = Request.Form["ConfirmPassword"];
                if (Password != confirmPassword)
                {
                    ViewBag.Error = "Passwords do not match";
                    return View();
                }

                // Hash password
                string hashedPassword = HashPassword(Password);

                // Insert directly using SQL
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO Users (FirstName, LastName, Email, PasswordHash, HourlyRate, Role) 
                        VALUES (@FirstName, @LastName, @Email, @PasswordHash, @HourlyRate, @Role)";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", FirstName);
                        command.Parameters.AddWithValue("@LastName", LastName);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                        command.Parameters.AddWithValue("@HourlyRate", decimal.Parse(HourlyRate));
                        command.Parameters.AddWithValue("@Role", Role);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            TempData["SuccessMessage"] = "Registration successful! Please login.";
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }

                ViewBag.Error = "Registration failed";
                return View();
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627) // Unique constraint violation
            {
                // User-friendly message for duplicate email
                ViewBag.Error = "This email address is already registered. Please use a different email or login with your existing account.";
                return View();
            }
            catch (Exception ex)
            {
                // Generic error message for other errors
                ViewBag.Error = "Registration failed. Please try again.";
                return View();
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}