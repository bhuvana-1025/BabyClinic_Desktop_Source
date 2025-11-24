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
using System.Windows.Shapes;

using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

using HospitalManagement.Communication;
using System.Text.RegularExpressions;
using System.Data;
using System.Net;
using System.Collections.ObjectModel;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for DatabaseBackup.xaml
    /// </summary>
    public partial class DatabaseBackup : Page
    {
        public DatabaseBackup()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {

            FolderBrowserDialog fbd = new FolderBrowserDialog();//use for save backup of database
            var result = fbd.ShowDialog();
            if (fbd.SelectedPath == "")
                return;
            System.IO.DirectoryInfo dir = new System.IO.DirectoryInfo(fbd.SelectedPath);
            var baseDir = dir.ToString().TrimEnd('\\') + "\\";
            txtFilePath.Text = baseDir.ToString();
           
        }

        private void btnBackUp_Click(object sender, RoutedEventArgs e)
        {
            // read connectionstring from config file
            var connectionString = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;

            // read backup folder from config file ("C:/temp/")
            if (txtFilePath.Text == "" || txtFilePath.Text == null)
            {
                System.Windows.MessageBox.Show("Enter the File Path", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }    
            var backupFolder = txtFilePath.Text;//folder location
                                   // var backupFolder = ConfigurationManager.AppSettings["BackupFolder"];
            var sqlConStrBuilder = new SqlConnectionStringBuilder(connectionString);

            // set backupfilename (you will get something like: "C:/temp/MyDatabase-2013-12-07.bak")
            var backupFileName = String.Format("{0}{1}-{2}.bak",
                backupFolder, sqlConStrBuilder.InitialCatalog,
                DateTime.Now.ToString("yyyy-MM-dd"));

            using (var connection = new SqlConnection(sqlConStrBuilder.ConnectionString))
            {
                var query = String.Format("BACKUP DATABASE {0} TO DISK='{1}'",
                    sqlConStrBuilder.InitialCatalog, backupFileName);

                using (var command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        System.Windows.MessageBox.Show("Database BackUp Successfully. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (System.Data.SqlClient.SqlException ex)
                    {
                        if(ex.Number == 3201)
                        {
                            System.Windows.MessageBox.Show("Access is denied for selected Directory/Folder.Kindly select another Directory/Folder to store Backup. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("Database BackUp Failed. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        
                    }
                        
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

    }
}
