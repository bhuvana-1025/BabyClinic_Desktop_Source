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
    /// Interaction logic for PatientPersonalInfo.xaml
    /// </summary>
    public partial class PatientPersonalInfo : Page
    {
        int m_nRegNo = 0;
        string m_strName = string.Empty;
        ConnectDB myDB = new ConnectDB();
        public PatientPersonalInfo(int nRegNo)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
            UpdatePatentInfo(nRegNo);
   
        }

        public void UpdatePatentInfo(int nRegNo)
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(nRegNo);
            txtMobileNo.Content = objPatient.m_mobileNo;
            txtPlace.Content = objPatient.m_Place;
            txtAddress.Text = objPatient.m_Address;
            txtFatherName.Content = objPatient.m_FatherName;
            txtMotherName.Content = objPatient.m_MotherName;
            dtDOB.Content = objPatient.m_DOB.Date.ToString();
            m_strName = objPatient.m_PatientName;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
