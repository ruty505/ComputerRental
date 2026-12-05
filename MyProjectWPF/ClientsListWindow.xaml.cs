using System.Windows;

namespace MyProjectWPF
{
    public partial class ClientsListWindow : Window
    {
        public ClientsListWindow()
        {
            InitializeComponent();
            clientsGrid.ItemsSource = ClientsData.Clients;
            txtCount.Text = $"סך הכול לקוחות: {ClientsData.Clients.Count}";
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            AddClientWindow addWindow = new AddClientWindow();
            addWindow.Show();
            Close();
        }
    }
}