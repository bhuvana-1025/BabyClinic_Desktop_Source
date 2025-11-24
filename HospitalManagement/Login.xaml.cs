using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using HospitalManagement.Communication;
using HospitalManagement.Pages;

using System.Data;


namespace HospitalManagement
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    class GlobalVariables
    {
        public static string UserRole;
        public static string UserID;
        public static string Password;
        public static string MsgCaption = "Baby Clinic";
        public static List<Medicine> m_lstGlobalMedicine = new List<Medicine>();
    }
    public partial class Login : Window
    {
        ConnectDB myDB = new ConnectDB();
        
        public Login()
        {
            InitializeComponent();
            MainMenu mainPage = new MainMenu();
            mainPage.ShowDialog();
            Application.Current.Shutdown();
        }
    }
}
