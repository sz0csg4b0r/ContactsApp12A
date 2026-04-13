using ContactsApp12A.Model;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ContactsApp12A
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Contact> contacts;
        
        public MainWindow()
        {
            InitializeComponent();
            contacts = new List<Contact>();
            ReadDatabase();
        }

        private void ReadDatabase()
        {
            using (SQLite.SQLiteConnection connection = new SQLite.SQLiteConnection(App.databasePath))
            {
                connection.CreateTable<Contact>();
                contacts = connection.Table<Contact>().ToList();
            }
            if (contacts!= null)
            {
                contactsListView.ItemsSource = contacts;
            }
        }

        private void newContactBtn_Click(object sender, RoutedEventArgs e)
        {
            NewContactWindow newContactWindow = new NewContactWindow();
            newContactWindow.ShowDialog();
            ReadDatabase();
        }

        private void filterBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //Adatszűrés
            var filteredList = contacts
                .Where(c=>c.Name.ToLower().Contains(filterBox.Text.ToLower())).ToList();
            //Adat->View
            contactsListView.ItemsSource = filteredList;


        }

        private void contactsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Kiválasztott objektum 
            Contact selectedContact = (Contact)contactsListView.SelectedItem;

            // 
            if(selectedContact != null)
            {
                ContactDetailsWindow contactDetailsWindow = new ContactDetailsWindow(selectedContact);
                contactDetailsWindow.ShowDialog();
                ReadDatabase();
            }

        }
    }
}