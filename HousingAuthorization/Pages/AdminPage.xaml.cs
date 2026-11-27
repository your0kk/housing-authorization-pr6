using System.Windows.Controls;

namespace HousingAuthorization.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage(string login)
        {
            InitializeComponent();
            welcomeText.Text = "Вы вошли как " + login + ".";
        }
    }
}
