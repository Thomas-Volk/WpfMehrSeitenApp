using System.Windows;

namespace WpfMehrseitenApp.Windows
{
    public partial class DetailsWindow : Window
    {
        public DetailsWindow(string customerName)
        {
            InitializeComponent();
            TxtCustomerName.Text = "Ausgewählter Kunde: " + customerName;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}