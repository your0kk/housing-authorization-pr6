using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using HousingAuthorization.Services;
using PasswordLibrary;

namespace HousingAuthorization.Pages
{
    public partial class Autho : Page
    {
        private string captchaCode = "";

        public Autho()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ResetForm();
            txtLogin.Focus();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                txtMessage.Text = "Введите логин и пароль.";
                return;
            }

            if (captchaCode.Length != 0 &&
                !string.Equals(txtCaptcha.Text.Trim(), captchaCode, StringComparison.OrdinalIgnoreCase))
            {
                ShowCaptcha("Код с полоски введён неверно. Попробуйте новый код.");
                return;
            }

            string roleCode;
            try
            {
                string passwordHash = PasswordHasher.HashPassword(password);
                roleCode = AuthorizationData.FindRole(login, passwordHash);
            }
            catch (SqlException)
            {
                txtPassword.Clear();
                txtMessage.Text = "Не удалось подключиться к базе ЖКХ.";
                return;
            }

            if (roleCode == null)
            {
                ShowCaptcha("Неверный логин или пароль.");
                return;
            }

            Page nextPage;
            switch (roleCode)
            {
                case "Resident":
                    nextPage = new Client(login);
                    break;
                case "Dispatcher":
                    nextPage = new DispatcherPage(login);
                    break;
                case "Admin":
                    nextPage = new AdminPage(login);
                    break;
                default:
                    txtPassword.Clear();
                    txtMessage.Text = "Для этой роли нет страницы.";
                    return;
            }

            ResetForm();
            NavigationService.Navigate(nextPage);
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
            NavigationService.Navigate(new Client(null));
        }

        private void ShowCaptcha(string message)
        {
            string nextCode;
            do
            {
                nextCode = CaptchaGenerator.CreateCode();
            }
            while (nextCode == captchaCode);

            captchaCode = nextCode;
            txtCaptchaCode.Text = captchaCode;
            txtCaptcha.Clear();
            txtPassword.Clear();
            captchaPanel.Visibility = Visibility.Visible;
            txtMessage.Text = message;
            txtPassword.Focus();
        }

        private void ResetForm()
        {
            txtLogin.Clear();
            txtPassword.Clear();
            txtCaptcha.Clear();
            txtCaptchaCode.Text = "";
            captchaCode = "";
            captchaPanel.Visibility = Visibility.Collapsed;
            txtMessage.Text = "";
        }
    }
}
