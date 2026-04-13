using System.Configuration;
using System.Data;
using System.Windows;

namespace ContactsApp12A
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //Adatbázis beállítás
        static string databaseName = "ContactsX.db";
        static string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        public static string databasePath = System.IO.Path.Combine(folderPath, databaseName);



    }

}
