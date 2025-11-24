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
using System.Text.RegularExpressions;

namespace HospitalManagement.Pages
{
    public class PatientInfoForProfile
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
    }
    public partial class PatientProfileForFrontOffice : Page
    {
        ConnectDB myDB = new ConnectDB();
        FilterControlStatus oFilter = new FilterControlStatus();
        Patient m_objPatient = new Patient();
        DataTable dtReport = new DataTable();
        bool bKeyup = false;
        PatientInfoForProfile m_selectedPatient = new PatientInfoForProfile();
        public PatientProfileForFrontOffice()
        {
            InitializeComponent();
            cmbFilter.Items.Add("Register Number");
            cmbFilter.Items.Add("Patient Name");
            cmbFilter.Items.Add("Mobile Number");
            cmbFilter.Items.Add("Appointment");
            cmbFilter.SelectedIndex = 0;
            dtDOB.SelectedDate = DateTime.Today;
            if (cmbGender.Items.Count > 0)
            {
                cmbGender.Items.Clear();
            }
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            SetUpPatients();
        }
        public void SetUpPatients()
        {
            SetDataGrid(myDB.GetAllPatient());
        }
        private void SetDataGrid(DataTable dt)
        {
            if (dtReport.Rows.Count > 0)
                dtReport.Rows.Clear();
            dtReport = dt;
            // ObservableCollection<PatientInfoForRevisit> collectionCaseHistory = new ObservableCollection<PatientInfoForRevisit>();
            var list = new PatientInfoForProfile[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var item = new PatientInfoForProfile
                {
                    SerialNo = i + 1,
                    RegNo = int.Parse(dt.Rows[i]["RegNo"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString(),
                    MobileNo = dt.Rows[i]["MobileNo"].ToString()
                };
                list[i] = item;
            }
            this.DataContext = list;
            if (oFilter.m_RegNo == 0 && oFilter.m_MobileNo == "" && oFilter.m_PatientName == "")
            {
                RefreshFilterControl();
            }
        }

        private void RefreshFilterControl()
        {
            oFilter.m_MobileNo = string.Empty;
            oFilter.m_PatientName = string.Empty;
            oFilter.m_RegNo = 0;
            txtName.Text = "";
            txtPlace.Text = "";
            txtDays.Text = "";
            txtYrs.Text = "";
            txtMonths.Text = "";
            txtFatherName.Text = "";
            txtMotherName.Text = "";
            txtAddress.Text = "";
            txtMobileNo.Text = "";
            cmbGender.SelectedIndex = 0;
            txtRegNo.Text = "";
            txtMobileNoUpdate.Text = "";
            txtPatientName.Text = "";
            cmbAppointment.SelectedIndex = -1;
            grd.SelectedIndex = -1;
            dtDOB.SelectedDate = DateTime.Now.Date;

        }
        private void CollapseAll()
        {
            stRegisterNo.Visibility = Visibility.Collapsed;
            stMobileNo.Visibility = Visibility.Collapsed;
            stPatientName.Visibility = Visibility.Collapsed;
            stAppointment.Visibility = Visibility.Collapsed;
            RefreshFilterControl();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetUpPatients();
        }

        private void cmbAppointment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string strSelectedValue = (string)cmbAppointment.SelectedItem;
            if (strSelectedValue != "" && strSelectedValue != null)
            {
                string[] tokens = strSelectedValue.ToString().Split('-');
                oFilter.m_RegNo = int.Parse(tokens[0]);
                SetDataGrid(myDB.FilterPatientInfo(oFilter));
            }
        }

        private void txtMobileNo_TextChanged(object sender, TextChangedEventArgs e)
        {
            oFilter.m_MobileNo = txtMobileNo.Text;
            DataTable dt = myDB.FilterPatientInfo(oFilter);
            SetDataGrid(dt);
        }

        private void txtPatientName_TextChanged(object sender, TextChangedEventArgs e)
        {
            oFilter.m_PatientName = txtPatientName.Text;
            DataTable dt = myDB.FilterPatientInfo(oFilter);
            SetDataGrid(dt);
        }

        private void txtRegNo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtRegNo.Text != "")
            {
                int n;
                if (int.TryParse(txtRegNo.Text, out n))
                {
                    oFilter.m_RegNo = int.Parse(txtRegNo.Text);
                }
                else
                {
                    oFilter.m_RegNo = 0;
                }
                SetDataGrid(myDB.FilterPatientInfo(oFilter));
                //UpdatePatentInfo(oFilter.m_RegNo);

            }
            else
            {
                oFilter.m_RegNo = 0;
                SetDataGrid(myDB.FilterPatientInfo(oFilter));

            }
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CollapseAll();
            if (cmbFilter.SelectedIndex == 0)//RegisterNo
            {
                stRegisterNo.Visibility = Visibility.Visible;
                SetDataGrid(myDB.GetAllPatient());
            }
            else if (cmbFilter.SelectedIndex == 1)//Patient Name
            {
                stPatientName.Visibility = Visibility.Visible;
                SetDataGrid(myDB.GetAllPatient());
            }

            else if (cmbFilter.SelectedIndex == 2)//mobile No
            {
                stMobileNo.Visibility = Visibility.Visible;
                SetDataGrid(myDB.GetAllPatient());
            }
            else
            {
                stAppointment.Visibility = Visibility.Visible;
                GetAppointmentList();
            }
        }
        public void GetAppointmentList()
        {
            if (cmbAppointment.Items.Count > 0)
                cmbAppointment.Items.Clear();
            DataTable dt = myDB.GetTodayAppointmentList();
            string strPatentName = string.Empty;
            string strRegNo = string.Empty;
            string strTimeSlot = string.Empty;
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    strRegNo = dt.Rows[i]["RegNo"].ToString();
                    strPatentName = dt.Rows[i]["Name"].ToString();
                    strTimeSlot = dt.Rows[i]["TimeSlot"].ToString();
                    cmbAppointment.Items.Add(strRegNo + "-" + strPatentName + "-" + strTimeSlot);
                }
                cmbAppointment.SelectedIndex = 0;
            }
        }
        private void grd_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            m_selectedPatient = grd.SelectedItem as PatientInfoForProfile;
            if (m_selectedPatient != null)
            {
                UpdatePatentInfo(m_selectedPatient.RegNo);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Enter the Patient Name", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (dtDOB.SelectedDate == null)
            {
                MessageBox.Show("DOB should not be Empty", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (txtMobileNoUpdate.Text == "")
            {
                MessageBox.Show("Enter the mobile number", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            m_objPatient.m_RegNo = m_selectedPatient.RegNo;
            m_objPatient.m_PatientName = txtName.Text;
            if (cmbGender.SelectedIndex == 0)
                m_objPatient.m_Gender = "Male";
            else
                m_objPatient.m_Gender = "Female";
            m_objPatient.m_mobileNo = txtMobileNoUpdate.Text;
            m_objPatient.m_Place = txtPlace.Text;
            m_objPatient.m_Address = txtAddress.Text;
            m_objPatient.m_FatherName = txtFatherName.Text;
            m_objPatient.m_MotherName = txtMotherName.Text;
            m_objPatient.m_DOB = (DateTime)dtDOB.SelectedDate;
            if (myDB.UpdatePatientInfo(m_objPatient))
                MessageBox.Show("Updated success", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            else
                MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void UpdatePatentInfo(int nRegNo)
        {         
            m_objPatient = myDB.GetPatientInfo(nRegNo);
            txtName.Text = m_objPatient.m_PatientName;
            dtDOB.SelectedDate = m_objPatient.m_DOB;
            Age myAge = new Age((DateTime)(Convert.ToDateTime(m_objPatient.m_DOB.ToString())).Date);
            txtYrs.Text = myAge.Years.ToString();
            txtMonths.Text= myAge.Months.ToString();
            txtDays.Text = myAge.Days.ToString();
            if (m_objPatient.m_Gender == "Male")
                cmbGender.SelectedIndex = 0;
            else
                cmbGender.SelectedIndex = 1;
            txtMobileNoUpdate.Text = m_objPatient.m_mobileNo;
            txtFatherName.Text = m_objPatient.m_FatherName;
            txtMotherName.Text = m_objPatient.m_MotherName;
            txtPlace.Text = m_objPatient.m_Place;
            txtAddress.Text = m_objPatient.m_Address;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshFilterControl();
            cmbFilter.SelectedIndex = 0;
        }

        private void dtDOB_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            Age myAge = new Age((DateTime)dtDOB.SelectedDate);
            txtYrs.Text = myAge.Years.ToString();
            txtMonths.Text = myAge.Months.ToString();
            txtDays.Text = myAge.Days.ToString();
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
       

        private void txtMobileNoUpdate_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void txtMobileNoUpdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtMobileNoUpdate.Text.Length >= 10)
                e.Handled = true;
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();

        }
    }
}
