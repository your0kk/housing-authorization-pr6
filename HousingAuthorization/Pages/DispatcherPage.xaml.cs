using System.Windows.Controls;

namespace HousingAuthorization.Pages
{
    public partial class DispatcherPage : Page
    {
        public DispatcherPage(string login)
        {
            InitializeComponent();
            welcomeText.Text = "Вы вошли как " + login + ".";
        }
    }
}
