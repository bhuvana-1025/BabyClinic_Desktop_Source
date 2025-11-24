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
    /// Interaction logic for DoctorPageNew.xaml
    /// </summary>
    
    public partial class DoctorPageNew : Window
    {
        ConnectDB myDB = new ConnectDB();
        List<string> lstOpenFile = new List<string>();
        List<string> lstCloseFile = new List<string>();
        DoctorHomePage objHomePage;
        OPPatientInfo m_objSelectedPatient;
        PatientCaseHistory objCaseHistory;
        RevisitPage objPersonalInfo;
        BookAppointmentForDoctor objBookAppointment;
        ConsultaionFee objConsultationFee;     
        MainPageHeader objMainPageHeader;     
        PaymentGateway objPaymentGateway;
        public DoctorPageNew(OPPatientInfo objSelectedPatient)
        {
            InitializeComponent();
            m_objSelectedPatient = objSelectedPatient;
        }


       
        // for this code image needs to be a project resource
        private BitmapImage LoadImage(string filename)
        {
            return new  BitmapImage(new Uri(filename, UriKind.RelativeOrAbsolute));
        }


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard story = (Storyboard)FindResource("shrinkStoryboard");
            imgCheckup.BeginStoryboard(story);
            imgCaseHistory.BeginStoryboard(story);
           
            imgProfile.BeginStoryboard(story);
            imgAppointment.BeginStoryboard(story);
           
            imgConsulationFee.BeginStoryboard(story);
           

            Storyboard storyTextBlock = (Storyboard)FindResource("shrinkStoryboardTextBlock");
            
            txtAppointment.BeginStoryboard(storyTextBlock);
            
            txtCaseHistory.BeginStoryboard(storyTextBlock);
            txtCheckUp.BeginStoryboard(storyTextBlock);
            txtConsultationFee.BeginStoryboard(storyTextBlock);
            txtPayment.BeginStoryboard(storyTextBlock);
            txtProfile.BeginStoryboard(storyTextBlock);
            objMainPageHeader = new MainPageHeader(m_objSelectedPatient.nRegNo);
            headerFrame.NavigationService.Navigate(objMainPageHeader);

        }

        private void image_MouseEnter(object sender, MouseEventArgs e)
        {
            Image image = sender as Image;
            Storyboard storyTextBlock = (Storyboard)FindResource("expandStoryboardTextBlock");
            if (image.Name == "imgCheckup")
                txtCheckUp.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgCaseHistory")
                txtCaseHistory.BeginStoryboard(storyTextBlock);         
            else if (image.Name == "imgProfile")
                txtProfile.BeginStoryboard(storyTextBlock);
            if (image.Name == "imgAppointment")
                txtAppointment.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgConsulationFee")
                txtConsultationFee.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgPayment")
                txtPayment.BeginStoryboard(storyTextBlock);
            
             Storyboard storyImage = (Storyboard)FindResource("expandStoryboard");
            image.BeginStoryboard(storyImage);
        }

        private void image_MouseLeave(object sender, MouseEventArgs e)
        {
            Image image = sender as Image;
            Storyboard storyTextBlock = (Storyboard)FindResource("shrinkStoryboardTextBlock");
            if (image.Name == "imgCheckup")
                txtCheckUp.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgCaseHistory")
                txtCaseHistory.BeginStoryboard(storyTextBlock);           
            else if (image.Name == "imgProfile")
                txtProfile.BeginStoryboard(storyTextBlock);
            if (image.Name == "imgAppointment")
                txtAppointment.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgConsulationFee")
                txtConsultationFee.BeginStoryboard(storyTextBlock);
            else if (image.Name == "imgPayment")
                txtPayment.BeginStoryboard(storyTextBlock);

            Storyboard storyImage = (Storyboard)FindResource("shrinkStoryboard");
            image.BeginStoryboard(storyImage);
        }

        private void imgCheckup_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (m_objSelectedPatient == null)
            {
                MessageBox.Show("Please select the patient from list", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            objHomePage = new DoctorHomePage(m_objSelectedPatient.nRegNo, m_objSelectedPatient.Name);
            mainFrame.NavigationService.Navigate(objHomePage);
        }

        private void imgCaseHistory_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (m_objSelectedPatient == null)
            {
                MessageBox.Show("Please select the patient from list", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            objCaseHistory = new PatientCaseHistory(m_objSelectedPatient.nRegNo);
            mainFrame.NavigationService.Navigate(objCaseHistory);
        }

        

        private void imgProfile_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (m_objSelectedPatient == null)
            {
                MessageBox.Show("Please select the patient from list", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            objPersonalInfo = new RevisitPage(m_objSelectedPatient.nRegNo);
            mainFrame.NavigationService.Navigate(objPersonalInfo);
        }

        private void imgAppointment_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (m_objSelectedPatient == null)
            {
                MessageBox.Show("Please select the patient from list", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            
            objBookAppointment = new BookAppointmentForDoctor(m_objSelectedPatient.nRegNo, m_objSelectedPatient.Name);
            mainFrame.NavigationService.Navigate(objBookAppointment);
        }

       

        private void imgConsulationFee_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (m_objSelectedPatient == null)
            {
                MessageBox.Show("Please select the patient from list", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
           
            objConsultationFee = new ConsultaionFee(m_objSelectedPatient.nRegNo, m_objSelectedPatient.Name);
            mainFrame.NavigationService.Navigate(objConsultationFee);
        }

        private void imgPayment_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
           
            objPaymentGateway = new PaymentGateway(m_objSelectedPatient.nRegNo);
            mainFrame.NavigationService.Navigate(objPaymentGateway);
        }
    }
}



