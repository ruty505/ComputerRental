using System.Linq;
using System.Windows;
using System.Windows.Media;
using DTOs;

namespace MyProjectWPF
{
    public partial class AddClientWindow : Window
    {
        public AddClientWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (firstName == "" || lastName == "" || phone == "")
            {
                ShowMessage("נא למלא את כל השדות", true);
                return;
            }

            if (phone.Length < 9 || !phone.All(c => char.IsDigit(c) || c == '-'))
            {
                ShowMessage("מספר הטלפון אינו תקין", true);
                return;
            }

            ClientDTO newClient = new ClientDTO
            {
                Id = ClientsData.GetNextId(),
                FirstName = firstName,
                LastName = lastName,
                Phone = phone,
                FullName = firstName + " " + lastName
            };
            ClientsData.Clients.Add(newClient);

            ClearFields();
            ShowMessage("הלקוח נוסף בהצלחה", false);
        }

        private void ShowList_Click(object sender, RoutedEventArgs e)
        {
            ClientsListWindow listWindow = new ClientsListWindow();
            listWindow.Show();
            Close();
        }

        private void ClearFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            txtFirstName.Focus();
        }

        private void ShowMessage(string message, bool isError)
        {
            txtMessage.Text = message;
            txtMessage.Foreground = isError ? Brushes.Firebrick : Brushes.SeaGreen;
        }
    }
}