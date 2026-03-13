using System.Windows;
using System.Windows.Controls;

namespace WpfMehrseitenApp.Pages
{
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
        }

        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            if (ChkDarkMode.IsChecked == true)
            {
                TxtResult.Text = "Dark Mode wurde aktiviert.";
            }
            else
            {
                TxtResult.Text = "Dark Mode wurde deaktiviert.";
            }
        }
    }
}