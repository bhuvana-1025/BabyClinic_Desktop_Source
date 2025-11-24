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

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        ConnectDB myDB = new ConnectDB();
        Patient objPatient = new Patient();
        bool bKeyup = false;
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void ClearAll()
        {
            txtName.Text = "";
            dtDOB.SelectedDate = DateTime.Today;
            txtName.Text = "";
            txtMobileNo.Text = "";
            txtAddress.Text = "";
            txtDays.Text = "";
            txtYrs.Text = "";
            txtMonths.Text = "";
            txtFatherName.Text = "";
            txtMotherName.Text = "";
            cmbGender.SelectedIndex = -1;
            txtPlace.Text = "";
            txtRegNo.Text = (myDB.GetMaxRegNo() + 1).ToString();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearAll();
        }

       
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            txtRegNo.Text = (myDB.GetMaxRegNo() + 1).ToString();
            if(cmbGender.Items.Count>0)
            {
                cmbGender.Items.Clear();
            }
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.SelectedIndex = 0;
        }

        private void dtDOB_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (bKeyup)
                return;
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
                nDOBMonth = dtDOB.Month+12 - nMonthFromDays;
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

        private void txtMobileNo_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void txtMobileNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtMobileNo.Text.Length >= 10)
                e.Handled = true;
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
            if (txtMobileNo.Text == "")
            {
                MessageBox.Show("Enter the mobile number", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            objPatient.m_RegNo = int.Parse(txtRegNo.Text);
            objPatient.m_PatientName = txtName.Text.ToString();
            objPatient.m_DOB = (DateTime)dtDOB.SelectedDate;
            objPatient.m_mobileNo = txtMobileNo.Text.ToString();
            objPatient.m_Address = txtAddress.Text.ToString();
            objPatient.m_Place = txtPlace.Text.ToString();
            objPatient.m_Gender = (string)cmbGender.SelectedItem;
            objPatient.m_FatherName = txtFatherName.Text.ToString();
            objPatient.m_MotherName = txtMotherName.Text.ToString();
            StringBuilder sb = new StringBuilder("");
            objPatient.m_CaseHistory = sb;
            int regNo = myDB.AddPatientDetails(objPatient);
            if (regNo != 0)
            {
                txtRegNo.Text = regNo.ToString();
                string strMsg = "Registered successfully.\nYour M.R Number is: \t" + regNo.ToString();
                MessageBox.Show(strMsg, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Registration Failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            ClearAll();
        }
    }

    public class Age
    {
        public int Years;
        public int Months;
        public int Days;

        public Age(DateTime Bday)
        {
            this.Count(Bday);
        }

        public Age(DateTime Bday, DateTime Cday)
        {
            this.Count(Bday, Cday);
        }

        public Age Count(DateTime Bday)
        {
            return this.Count(Bday, DateTime.Today);
        }

        public Age Count(DateTime Bday, DateTime Cday)
        {
            if ((Cday.Year - Bday.Year) > 0 ||
                (((Cday.Year - Bday.Year) == 0) && ((Bday.Month < Cday.Month) ||
                  ((Bday.Month == Cday.Month) && (Bday.Day <= Cday.Day)))))
            {
                int DaysInBdayMonth = DateTime.DaysInMonth(Bday.Year, Bday.Month);
                int DaysRemain = Cday.Day + (DaysInBdayMonth - Bday.Day);

                if (Cday.Month > Bday.Month)
                {
                    this.Years = Cday.Year - Bday.Year;
                    this.Months = Cday.Month - (Bday.Month + 1) + Math.Abs(DaysRemain / DaysInBdayMonth);
                    this.Days = (DaysRemain % DaysInBdayMonth + DaysInBdayMonth) % DaysInBdayMonth;
                }
                else if (Cday.Month == Bday.Month)
                {
                    if (Cday.Day >= Bday.Day)
                    {
                        this.Years = Cday.Year - Bday.Year;
                        this.Months = 0;
                        this.Days = Cday.Day - Bday.Day;
                    }
                    else
                    {
                        this.Years = (Cday.Year - 1) - Bday.Year;
                        this.Months = 11;
                        this.Days = DateTime.DaysInMonth(Bday.Year, Bday.Month) - (Bday.Day - Cday.Day);
                    }
                }
                else
                {
                    this.Years = (Cday.Year - 1) - Bday.Year;
                    this.Months = Cday.Month + (11 - Bday.Month) + Math.Abs(DaysRemain / DaysInBdayMonth);
                    this.Days = (DaysRemain % DaysInBdayMonth + DaysInBdayMonth) % DaysInBdayMonth;
                }
            }
            else
            {
                this.Years = 0;
                this.Months = 0;
                this.Days = 0;
                MessageBox.Show("Birthday date must be earlier than current date", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                //throw new ArgumentException("Birthday date must be earlier than current date");
            }
            return this;
        }


    }
}