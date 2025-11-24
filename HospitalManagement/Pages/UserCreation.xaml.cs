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

using System.Data;
using HospitalManagement.Communication;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for UserCreation.xaml
    /// </summary>
    public partial class UserCreation : Page
    {
        ConnectDB myDB = new ConnectDB();
        public UserCreation()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            cmbCategory.Items.Add("Doctor");
            cmbCategory.Items.Add("Nurse");
            cmbCategory.Items.Add("Administrator");
            cmbCategory.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtUserName.Text == "" || txtPassword.Text == "")
            {
                FocusManager.SetFocusedElement(FocusManager.GetFocusScope(stUsername), txtUserName);
                return;
            }
            else
            {
                if (myDB.CheckAlreadyUserExist(txtUserName.Text, txtPassword.Text))
                {
                    MessageBox.Show("User  already created.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            if (myDB.CreateNewUser(txtUserName.Text, txtPassword.Text, (string)cmbCategory.SelectedItem) == true)
            {
                MessageBox.Show("User Created Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);     
            }
            else
                MessageBox.Show("Failed to Create", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void Refresh()
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
            cmbCategory.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
        }
    }
}
