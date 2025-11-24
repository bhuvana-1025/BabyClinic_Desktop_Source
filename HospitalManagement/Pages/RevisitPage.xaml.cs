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
using System.Data;
using System.Net;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;

namespace HospitalManagement.Pages
{
    /// <summary>
  
    public partial class RevisitPage : Page
    {
        ConnectDB myDB = new ConnectDB();
        FilterControlStatus oFilter = new FilterControlStatus();
        DataTable dtReport = new DataTable();
        PatientInfoForRevisit m_selectedPatient = new PatientInfoForRevisit();
        Patient m_objPatient = new Patient();
        bool bFill = false;
        bool bKeyup = false;
        int m_nRegNo = 0;
        public RevisitPage(int nRegNo)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
            btnUpdate.IsEnabled = false;
        }
        private void UpdateButtonStatus()
        {
            if (bFill)
                return;
            if (m_objPatient.m_RegNo == 0)
                return;
            bool bEnable = false;
            if (m_objPatient.m_mobileNo.CompareTo(txtMobileNoEdit.Text) != 0)
                bEnable = true;
            if (m_objPatient.m_PatientName.CompareTo(txtName.Text) != 0)
                bEnable = true;
            if (m_objPatient.m_Gender.CompareTo((string)CMBGender.SelectedItem) != 0)
                bEnable = true;
            if (m_objPatient.m_Place.CompareTo(txtPlace.Text) != 0)
                bEnable = true;
            if (m_objPatient.m_Address.CompareTo(txtAddress.Text) != 0)
                bEnable = true;
            if (m_objPatient.m_FatherName.CompareTo(txtFatherName.Text) != 0)
                bEnable = true;
            if (m_objPatient.m_MotherName.CompareTo(txtMotherName.Text) != 0)
                bEnable = true;
            DateTime dt = (DateTime)dtDOB.SelectedDate;
            if (m_objPatient.m_DOB.Date.CompareTo(dt.Date) != 0)
                bEnable = true;
            if (bEnable)
                btnUpdate.IsEnabled = true;
            else
                btnUpdate.IsEnabled = false;
        }
        
        private void RefreshFilterControl()
        {
            UpdatePatentInfo(m_nRegNo);
            btnUpdate.IsEnabled = false;
        }



        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            btnUpdate.IsEnabled = false;
            
            if (CMBGender.Items.Count > 0)
            {
                CMBGender.Items.Clear();
            }
            CMBGender.Items.Add("Male");
            CMBGender.Items.Add("Female");
            UpdatePatentInfo(m_nRegNo);
        }

       
        private void UpdatePatentInfo(int nRegNo)
        {
            bFill = true;
            m_objPatient = myDB.GetPatientInfo(nRegNo);
            txtRegNoEdit.Content = m_objPatient.m_RegNo;
            txtName.Text = m_objPatient.m_PatientName;
            if (m_objPatient.m_Gender == "Male")
                CMBGender.SelectedIndex = 0;
            else
                CMBGender.SelectedIndex = 1;
            txtMobileNoEdit.Text = m_objPatient.m_mobileNo;
            txtPlace.Text = m_objPatient.m_Place;
            txtAddress.Text = m_objPatient.m_Address;
            txtFatherName.Text = m_objPatient.m_FatherName;
            txtMotherName.Text = m_objPatient.m_MotherName;
            dtDOB.SelectedDate = m_objPatient.m_DOB;
            bFill = false;
        }
       

       

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshFilterControl();
        }

        private void txtHeight_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void txtWeight_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void txtHC_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if(txtName.Text == "")
            {
                MessageBox.Show("Patient name should not be empty. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            m_objPatient.m_RegNo = int.Parse(txtRegNoEdit.Content.ToString());
            m_objPatient.m_PatientName = txtName.Text;
            if (CMBGender.SelectedIndex == 0)
                m_objPatient.m_Gender = "Male";
            else
                m_objPatient.m_Gender = "Female";
            m_objPatient.m_Place = txtPlace.Text;
            m_objPatient.m_Address = txtAddress.Text;
            m_objPatient.m_FatherName = txtFatherName.Text;
            m_objPatient.m_MotherName = txtMotherName.Text;
            m_objPatient.m_DOB = (DateTime)dtDOB.SelectedDate;
            if (myDB.UpdatePatientInfo(m_objPatient))
                MessageBox.Show("Updated success", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            btnUpdate.IsEnabled = false;
        }

 



        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            RefreshFilterControl();
            btnUpdate.IsEnabled = false;
        }

        private void txtYrs_KeyUp(object sender, KeyEventArgs e)
        {
            bKeyup = true;
            int nMonth = 0;
            int nYear = 0;
            int nDays = 0;
            if (txtYrs.Text == "" || txtYrs.Text == null)
                return;
            else
                nYear = int.Parse(txtYrs.Text);
            if (txtMonths.Text == "" || txtMonths.Text == null)
                nMonth = 0;
            else
                nMonth = int.Parse(txtMonths.Text);

            if (txtDays.Text == "" || txtDays.Text == null)
                nDays = 0;
            else
                nDays = int.Parse(txtDays.Text);

            dtDOB.SelectedDate = DOB(nYear, nMonth, nDays);
            bKeyup = false;
        }

        private void txtMonths_KeyUp(object sender, KeyEventArgs e)
        {
            bKeyup = true;
            int nMonth = 0;
            int nYear = 0;
            int nDays = 0;

            if (txtMonths.Text == "" || txtMonths.Text == null)
                return;
            else
                nMonth = int.Parse(txtMonths.Text);

            if (txtYrs.Text == "" || txtYrs.Text == null)
                nYear = 0;
            else
                nYear = int.Parse(txtYrs.Text);
            if (txtDays.Text == "" || txtDays.Text == null)
                nDays = 0;
            else
                nDays = int.Parse(txtDays.Text);

            dtDOB.SelectedDate = DOB(nYear, nMonth, nDays);
            bKeyup = false;
        }

        private void txtDays_KeyUp(object sender, KeyEventArgs e)
        {
            bKeyup = true;
            int nMonth = 0;
            int nYear = 0;
            int nDays = 0;
            if (txtDays.Text == "" || txtDays.Text == null)
                return;
            else
                nDays = int.Parse(txtDays.Text);
            if (txtMonths.Text == "" || txtMonths.Text == null)
                nMonth = 0;
            else
                nMonth = int.Parse(txtMonths.Text);

            if (txtYrs.Text == "" || txtYrs.Text == null)
                nYear = 0;
            else
                nYear = int.Parse(txtYrs.Text);

            dtDOB.SelectedDate = DOB(nYear, nMonth, nDays);
            bKeyup = false;
        }

        public DateTime DOB(int nYear, int nMonths, int nDays)
        {
            int nDOBMonth = 0;
            int nDOBYear = 0;
            int nDOBDay = 0;
            DateTime dtDOB = DateTime.Today;
            int nTotalDays = (nYear * 365 + nMonths * 30 + nDays);
            int nYearFromDays = (int)(nTotalDays / 365);
            int remainderYear = nTotalDays % 365;
            int nMonthFromDays = (int)(remainderYear / 30);
            int nDaysFromDays = remainderYear % 30;

            nDOBYear = dtDOB.Year - nYearFromDays;
            if (nMonthFromDays >= dtDOB.Month)
            {
                nDOBMonth = dtDOB.Month + 12 - nMonthFromDays;
                nDOBYear = dtDOB.Year - nYearFromDays - 1;
            }
            else
            {
                nDOBMonth = dtDOB.Month - nMonthFromDays;
            }

            if (nDaysFromDays > dtDOB.Day)
            {
                nDOBDay = (dtDOB.Day + 30) - nDaysFromDays;
            }
            else
            {
                nDOBDay = dtDOB.Day - nDaysFromDays;
            }

            dtDOB = new DateTime(nDOBYear, nDOBMonth, nDOBDay);
            return dtDOB;
        }

        private void dtDOB_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtonStatus();
            Age myAge = new Age((DateTime)dtDOB.SelectedDate);
            txtYrs.Text = myAge.Years.ToString();
            txtMonths.Text = myAge.Months.ToString();
            txtDays.Text = myAge.Days.ToString();
        }

        private void txtName_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateButtonStatus();
        }

        private void CMBGender_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtonStatus();
        }

        private void txtMobileNoEdit_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateButtonStatus();
           
        }

        private void txtAddress_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateButtonStatus();
        }

        private void txtPlace_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateButtonStatus();
        }

        private void txtFatherName_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateButtonStatus();
        }

        private void txtMotherName_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateButtonStatus();
        }
    }
}
