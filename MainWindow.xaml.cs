using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace hotel
{
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "Data Source=DESKTOP-MTKB0QR\\SQLEXPRESS;Initial Catalog=otel;Integrated Security=True"; // замените на ваши параметры
        private bool isRegisterMode = false; // по умолчанию — вход

        public MainWindow()
        {
            InitializeComponent();
        }

        private void SwitchModeButton_Click(object sender, RoutedEventArgs e)
        {
            isRegisterMode = !isRegisterMode;
            if (isRegisterMode)
            {
                TitleText.Text = "Регистрация";
                ActionButton.Content = "Зарегистрироваться";
                SwitchModeButton.Content = "Уже есть аккаунт? Войти";
                EmailPanel.Visibility = Visibility.Visible;
            }
            else
            {
                TitleText.Text = "Войти";
                ActionButton.Content = "Войти";
                SwitchModeButton.Content = "Регистрация";
                EmailPanel.Visibility = Visibility.Collapsed;
            }
            ClearFields();
        }

        private void ClearFields()
        {
            UsernameTextBox.Text = "";
            PasswordBox.Password = "";
            EmailTextBox.Text = "";
            StatusTextBlock.Text = "";
        }

        private void ActionButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            string email = EmailTextBox.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                (isRegisterMode && string.IsNullOrWhiteSpace(email)))
            {
                StatusTextBlock.Text = "Пожалуйста, заполните все поля.";
                return;
            }

            if (isRegisterMode)
            {
                RegisterUser(username, password, email);
            }
            else
            {
                LoginUser(username, password);
            }
        }

        private void RegisterUser(string username, string password, string email)
        {
            string passwordHash = HashPassword(password);
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Проверка, есть ли уже такой пользователь
                    string checkQuery = "SELECT COUNT(*) FROM [dbo].[Users] WHERE Username=@Username";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Username", username);

                    conn.Open();

                    int userCount = (int)checkCmd.ExecuteScalar();
                    if (userCount > 0)
                    {
                        StatusTextBlock.Text = "Пользователь с таким логином уже существует.";
                        return;
                    }

                    // Вставка нового пользователя
                    string query = "INSERT INTO [dbo].[Users] (Username, PasswordHash, Email) VALUES (@Username, @PasswordHash, @Email)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.ExecuteNonQuery();

                    StatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                    StatusTextBlock.Text = "Регистрация успешно завершена! Можете войти.";
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                StatusTextBlock.Text = "Ошибка: " + ex.Message;
            }
        }

        private void LoginUser(string username, string password)
        {
            string passwordHash = HashPassword(password);
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM [dbo].[Users] WHERE Username=@Username AND PasswordHash=@PasswordHash";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                    conn.Open();

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        StatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                        StatusTextBlock.Text = "Вы успешно вошли!";
                        // Тут можно перейти к следующему окну или функционалу
                    }
                    else
                    {
                        StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                        StatusTextBlock.Text = "Неверный логин или пароль.";
                    }
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                StatusTextBlock.Text = "Ошибка: " + ex.Message;
            }
        }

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