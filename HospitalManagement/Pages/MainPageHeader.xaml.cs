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

using System.Collections.ObjectModel;
using HospitalManagement.Communication;
using System.Text.RegularExpressions;
using System.Data;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for MainPageHeader.xaml
    /// </summary>
    public partial class MainPageHeader : Page
    {
        public int m_nRegNo = 0;
        ConnectDB myDB = new ConnectDB();
        public MainPageHeader(int nRegNo)
        {
            m_nRegNo = nRegNo;
            InitializeComponent();
        }
        // for this code image needs to be a project resource
        private BitmapImage LoadImage(string filename)
        {
            return new BitmapImage(new Uri(filename, UriKind.RelativeOrAbsolute));
        }
        private void UpdatePatentInfo(int nRegNo)
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(nRegNo);
            txtRegNo.Content = objPatient.m_RegNo;
            txtName.Content = objPatient.m_PatientName;
            Age myAge = new Age((DateTime)objPatient.m_DOB.Date);
            txtAge.Content = myAge.Years.ToString() + " Years: " + myAge.Months.ToString() + " Months: " + myAge.Days.ToString() + " Days  /"+ objPatient.m_Gender;
            BitmapImage seletedGender = LoadImage("\\Images\\Default_Female.ico");
            if (objPatient.m_Gender == "Male")
                seletedGender = LoadImage("\\Images\\Default_Boy.ico");
            imgGender.Source = seletedGender;
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdatePatentInfo(m_nRegNo);
        }
    }
}
