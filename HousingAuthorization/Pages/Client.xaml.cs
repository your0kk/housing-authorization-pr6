using System.Windows.Controls;

namespace HousingAuthorization.Pages
{
    public partial class Client : Page
    {
        public Client(string login)
        {
            InitializeComponent();

            if (login == null)
            {
                Title = "Гостевой режим";
                heading.Text = "Гостевой режим";
                welcomeText.Text = "Вы вошли как гость.";
                descriptionText.Text = "Для входа в личный кабинет вернитесь на страницу авторизации.";
            }
            else
            {
                Title = "Жилец";
                welcomeText.Text = "Вы вошли как " + login + ".";
                descriptionText.Text = "Раздел жильца по лицевому счёту.";
            }
        }
    }
}
