using System.Windows;
using System.Windows.Controls;
using WpfMehrseitenApp.Windows;

namespace WpfMehrseitenApp.Pages
{
    public partial class CustomersPage : Page
    {
        public CustomersPage()
        {
            InitializeComponent();
        }

        private void OpenDetails_Click(object sender, RoutedEventArgs e)
        {
            string selectedCustomer = "Kein Kunde ausgewählt";

            if (CustomerList.SelectedItem is ListBoxItem item)
            {
                selectedCustomer = item.Content.ToString();
            }

            DetailsWindow detailsWindow = new DetailsWindow(selectedCustomer);
            detailsWindow.ShowDialog();
        }
    }
}