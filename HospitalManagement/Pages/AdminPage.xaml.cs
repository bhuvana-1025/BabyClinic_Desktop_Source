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

using System.Windows.Media.Animation;

using System.Collections.ObjectModel;
using HospitalManagement.Communication;
using System.Text.RegularExpressions;
using System.Data;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        UserCreation objUserCreation;
        MainPageHeaderLabel objMainPageHeaderLabel;
        UserListPage objUserListPage;
        DatabaseBackup objDatabaseBackup;
        DrugsStockAddUpdatePage objDrugsStockAddUpdatePage;

        public AdminPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard story = (Storyboard)FindResource("shrinkStoryboard");
            imgRegister.BeginStoryboard(story);
            imgBackUp.BeginStoryboard(story);
            imgDrugs.BeginStoryboard(story);
            imgUser.BeginStoryboard(story);
            Storyboard storyTextBlock = (Storyboard)FindResource("shrinkStoryboardTextBlock");
            txtRegister.BeginStoryboard(storyTextBlock);
            txtUserlist.BeginStoryboard(storyTextBlock);
            txtDataBackup.BeginStoryboard(storyTextBlock);
            txtDrugs.BeginStoryboard(storyTextBlock);
        }

        private void imgDrugs_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Drugs Entry");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objDrugsStockAddUpdatePage = new DrugsStockAddUpdatePage();
            mainFrame.NavigationService.Navigate(objDrugsStockAddUpdatePage);
            
        }

        private void imgRegister_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("User Creation");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objUserCreation = new UserCreation();
            mainFrame.NavigationService.Navigate(objUserCreation);
        }

        private void imgUser_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("User List");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objUserListPage = new UserListPage();
            mainFrame.NavigationService.Navigate(objUserListPage);
            
        }

        private void imgBackUp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Data Backup");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objDatabaseBackup = new DatabaseBackup();
            mainFrame.NavigationService.Navigate(objDatabaseBackup);
        }

        private void image_MouseLeave(object sender, MouseEventArgs e)
        {
            Image image = sender as Image;
            Storyboard storyTextBlock = (Storyboard)FindResource("shrinkStoryboardTextBlock");
            if (image.Name == "imgRegister")
                txtRegister.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgUser")
                txtUserlist.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgDrugs")
                txtDrugs.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgBackUp")
                txtDataBackup.BeginStoryboard(storyTextBlock);

            Storyboard storyImage = (Storyboard)FindResource("shrinkStoryboard");
            image.BeginStoryboard(storyImage);
        }

        private void image_MouseEnter(object sender, MouseEventArgs e)
        {
            Image image = sender as Image;
            Storyboard storyTextBlock = (Storyboard)FindResource("expandStoryboardTextBlock");
            if (image.Name == "imgRegister")
                txtRegister.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgUser")
                txtUserlist.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgDrugs")
                txtDrugs.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgBackUp")
                txtDataBackup.BeginStoryboard(storyTextBlock);

            Storyboard storyImage = (Storyboard)FindResource("expandStoryboard");
            image.BeginStoryboard(storyImage);
        }
    }
}
