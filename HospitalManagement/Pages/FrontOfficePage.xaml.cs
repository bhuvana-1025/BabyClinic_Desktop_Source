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
    /// Interaction logic for FrontOfficePage.xaml
    /// </summary>
    public partial class FrontOfficePage : Page
    {
        MainPageHeaderLabel objMainPageHeaderLabel;
        RegisterPage objRegisterPage;
        // RevisitPage objRevisitPage;
        Search objSearch;
        BookAppointmentForFrontOffice objBookAppointmentForFrontOffice;
        PatientProfileForFrontOffice objPatientProfileForFrontOffice;
        
        DrugsStockAddUpdatePage objDrugsStockAddUpdatePage;
        Account objAccount;
        AppointmentHistory objAppointmentHistory;
        DatabaseBackup objDatabaseBackup;
        ConnectDB myDB = new ConnectDB();
        public FrontOfficePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard story = (Storyboard)FindResource("shrinkStoryboard");
            imgRegister.BeginStoryboard(story);
            imgRevisit.BeginStoryboard(story);   
            imgAppointment.BeginStoryboard(story);
            imgMedicine.BeginStoryboard(story);
            imgAccountCollection.BeginStoryboard(story);
            imgAppointmentHistory.BeginStoryboard(story);
            imgBackUp.BeginStoryboard(story);
            Storyboard storyTextBlock = (Storyboard)FindResource("shrinkStoryboardTextBlock");
            txtRegister.BeginStoryboard(storyTextBlock);
            txtRevisit.BeginStoryboard(storyTextBlock);
            txtAppointment.BeginStoryboard(storyTextBlock);
            txtAccount.BeginStoryboard(storyTextBlock);
            txtMedicine.BeginStoryboard(storyTextBlock);
            txtAppointmentHistory.BeginStoryboard(storyTextBlock);
            txtDataBackup.BeginStoryboard(storyTextBlock);
            myDB.ClearPreviousRecordAppointment();
        }

        private void image_MouseEnter(object sender, MouseEventArgs e)
        {
            Image image = sender as Image;
            Storyboard storyTextBlock = (Storyboard)FindResource("expandStoryboardTextBlock");
            if (image.Name == "imgRegister")
                txtRegister.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgRevisit")
                txtRevisit.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgAppointment")
                txtAppointment.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgMedicine")
                txtMedicine.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgAccountCollection")
                txtAccount.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgAppointmentHistory")
                txtAppointmentHistory.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgBackUp")
                txtDataBackup.BeginStoryboard(storyTextBlock);
            Storyboard storyImage = (Storyboard)FindResource("expandStoryboard");
            image.BeginStoryboard(storyImage);
        }

        private void image_MouseLeave(object sender, MouseEventArgs e)
        {
            Storyboard storyTextBlock = (Storyboard)FindResource("shrinkStoryboardTextBlock");
            Image image = sender as Image;
            if (image.Name == "imgRegister")
                txtRegister.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgRevisit")
                txtRevisit.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgAppointment")
                txtAppointment.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgMedicine")
                txtMedicine.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgAccountCollection")
                txtAccount.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgAppointmentHistory")
                txtAppointmentHistory.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgBackUp")
                txtDataBackup.BeginStoryboard(storyTextBlock);
            Storyboard storyImage = (Storyboard)FindResource("shrinkStoryboard");
            image.BeginStoryboard(storyImage);
        }

      

        private void imgRegister_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Registration Form");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objRegisterPage = new RegisterPage();
            mainFrame.NavigationService.Navigate(objRegisterPage);
        }

        private void imgRevisit_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Consultation Entry");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objSearch = new Search();
            mainFrame.NavigationService.Navigate(objSearch);
            
        }

        private void imgAppointment_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Book Appointment");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objBookAppointmentForFrontOffice = new BookAppointmentForFrontOffice();
            mainFrame.NavigationService.Navigate(objBookAppointmentForFrontOffice);
            
        }

        private void imgProfile_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Patient Profile");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objPatientProfileForFrontOffice = new PatientProfileForFrontOffice();
            mainFrame.NavigationService.Navigate(objPatientProfileForFrontOffice);
        }

      

        private void imgMedicine_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Medicine");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objDrugsStockAddUpdatePage = new DrugsStockAddUpdatePage();
            mainFrame.NavigationService.Navigate(objDrugsStockAddUpdatePage);
        }

        private void imgAccountCollection_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Account Summary");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objAccount = new Account();
            mainFrame.NavigationService.Navigate(objAccount);
        }

        private void imgAppointmentHistory_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Appointment Summary");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objAppointmentHistory = new AppointmentHistory();
            mainFrame.NavigationService.Navigate(objAppointmentHistory);
        }

        private void imgBackUp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            objMainPageHeaderLabel = new MainPageHeaderLabel("Data Backup");
            headerFrame.NavigationService.Navigate(objMainPageHeaderLabel);
            objDatabaseBackup = new DatabaseBackup();
            mainFrame.NavigationService.Navigate(objDatabaseBackup);
        }
    }
}
