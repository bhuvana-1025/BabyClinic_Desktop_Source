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
using System.Text.RegularExpressions;
using System.Data;
using System.Net;
using System.Collections.ObjectModel;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for UserListPage.xaml
    /// </summary>
    public partial class UserListPage : Page
    {
        ConnectDB myDB = new ConnectDB();
        UserInfo m_selectedUserData = new UserInfo();
        public UserListPage()
        {
            InitializeComponent();
            cmbCategory.Items.Add("Doctor");
            cmbCategory.Items.Add("Nurse");
            cmbCategory.Items.Add("Administrator");
            cmbCategory.SelectedIndex = 0;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
            btnDelete.IsEnabled = false;
            btnUpdate.IsEnabled = false;
        }

        private void SetDataGrid()
        {
            if (datagrid.Items.Count > 0)
            {
                datagrid.ItemsSource = null;
            }
            ObservableCollection<UserInfo> collectionUserData = new ObservableCollection<UserInfo>();
            DataTable dt = myDB.GetUsetList();

            var list = new UserInfo[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                collectionUserData.Add(new UserInfo()
                {
                    SerialNo = i + 1,
                    UserName = dt.Rows[i]["User_Id"].ToString(),
                    Password = dt.Rows[i]["Password"].ToString(),
                    Role= dt.Rows[i]["UserRole"].ToString()
                });
            }
            datagrid.ItemsSource = collectionUserData;
            datagrid.Items.Refresh();

        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Reset();
        }

        private void Reset()
        {
            txtPassword.Text = "";
            txtUserName.Text = "";
            cmbCategory.SelectedIndex = 0;
            datagrid.SelectedIndex = -1;
            btnDelete.IsEnabled = false;
            btnUpdate.IsEnabled = false;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtUserName.Text == "" || txtPassword.Text == "")
            {
                FocusManager.SetFocusedElement(FocusManager.GetFocusScope(stUsername), txtUserName);
                return;
            }
            if (myDB.UpdateLogin(txtUserName.Text, txtPassword.Text, cmbCategory.SelectedItem as string))
            {
                MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                SetDataGrid();
                Reset();
            }
            else
            {
                MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Do you want to Delete the selected User", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
               if( myDB.DeleteUser(txtUserName.Text))
                {
                    MessageBox.Show("Deleted Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    SetDataGrid();
                    Reset();
                }
               else

                    MessageBox.Show("Failed to Delete", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
         }
        public void FillControls(UserInfo objUserData)
        {
            txtUserName.Text = objUserData.UserName;
            txtPassword.Text = objUserData.Password;
            string cmbstring = objUserData.Role;

            if (cmbstring.CompareTo("Doctor") == 0)
                cmbCategory.SelectedIndex = 0;
            else if (cmbstring.CompareTo("Nurse") == 0)
                cmbCategory.SelectedIndex = 1;
            else if (cmbstring.CompareTo("Administrator") == 0)
                cmbCategory.SelectedIndex = 2;
        }
        private void datagrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            m_selectedUserData = datagrid.SelectedItem as UserInfo;
            if (m_selectedUserData != null)
            {
                FillControls(m_selectedUserData);
                btnDelete.IsEnabled = true;
                btnUpdate.IsEnabled = true;
            }
            else
            {
                btnDelete.IsEnabled = false;
                btnUpdate.IsEnabled = false;
            }
               
        }

        private void datagrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
