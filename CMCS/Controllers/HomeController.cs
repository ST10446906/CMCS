using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace CMCS.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string role)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
                {
                    TempData["ErrorMessage"] = "Please enter email, password, and select a role.";
                    return View("Index");
                }

                string hashedPassword = HashPassword(password);
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT UserId, FirstName, LastName, Email, Role FROM Users WHERE Email = @Email AND PasswordHash = @PasswordHash AND Role = @Role";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                        command.Parameters.AddWithValue("@Role", role);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                HttpContext.Session.SetString("UserId", reader["UserId"].ToString());
                                HttpContext.Session.SetString("UserRole", reader["Role"].ToString());
                                HttpContext.Session.SetString("UserName", $"{reader["FirstName"]} {reader["LastName"]}");

                                TempData["SuccessMessage"] = $"Welcome, {reader["FirstName"]}!";

                                // ✅ CORRECT REDIRECTS
                                if (role == "Lecturer")
                                    return RedirectToAction("Index", "Lecturer");
                                else if (role == "Coordinator")
                                    return RedirectToAction("Index", "Coordinator");
                                else if (role == "Manager")
                                    return RedirectToAction("Index", "Manager");
                                else
                                    return RedirectToAction("Index", "Home");
                            }
                            else
                            {
                                TempData["ErrorMessage"] = "Invalid email, password, or role.";
                                return View("Index");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Login failed. Please try again.";
                return View("Index");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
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