using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

namespace hotel.Controllers
{
    public class AccountController : Controller
    {
        private readonly string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // Регистрация
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string username, string password, string email)
        {
            string passwordHash = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO [otel].[dbo].[Users] (Username, PasswordHash, Email) VALUES (@Username, @PasswordHash, @Email)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Обработка ошибок (например, дублирование логина)
                    ViewBag.Error = "Ошибка при регистрации: " + ex.Message;
                    return View();
                }
            }

            return RedirectToAction("Login");
        }

        // Вход
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            string passwordHash = HashPassword(password);
            string storedHash = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PasswordHash FROM [otel].[dbo].[Users] WHERE Username=@Username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                    storedHash = result.ToString();
            }

            if (storedHash != null && storedHash == passwordHash)
            {
                // Вход успешен
                Session["User"] = username;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Неверное имя пользователя или пароль.";
                return View();
            }
        }

        // Метод для хеширования пароля
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}