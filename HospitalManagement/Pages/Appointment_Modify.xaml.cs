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

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for Appointment_Modify.xaml
    /// </summary>
    public partial class Appointment_Modify : Window
    {
        ConnectDB myDB = new ConnectDB();
        FilterControlStatus oFilter = new FilterControlStatus();
        int m_nRegNo = 0;
        DateTime m_dtAppointment;
        public Appointment_Modify(int nRegNo,DateTime dtDateAppointment)
        {
            InitializeComponent();
            cmbTimeSlot.Items.Add("6-7 PM");
            cmbTimeSlot.Items.Add("7-8 PM");
            cmbTimeSlot.Items.Add("8-9 PM");
            m_dtAppointment = dtDateAppointment;
            m_nRegNo = nRegNo;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
         {
            //ClearAll();
            RefreshFilterControl();
            oFilter.m_RegNo = m_nRegNo;
            dtDOA.SelectedDate = m_dtAppointment.Date;
            SetPatientInfo(myDB.GetPatientInfoForView(oFilter));
            EnableDisableTimeSlot();
            SetAppointmentInfo(myDB.GetAppointmentInfo(m_nRegNo, m_dtAppointment));
            
        }

        private void dtDOA_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableDisableTimeSlot();
        }
      
        private void RefreshFilterControl()
        {
            oFilter.m_MobileNo = string.Empty;
            oFilter.m_PatientName = string.Empty;
            oFilter.m_RegNo = 0;
        }
        private void SetPatientInfo(DataTable myDataSet)
        {
            if (myDataSet.Rows.Count > 0)
            {
                lblRegNo.Content = int.Parse(myDataSet.Rows[0]["RegNo"].ToString());
                lblName.Content = myDataSet.Rows[0]["Name"].ToString();
                lblDOB.Content = (Convert.ToDateTime(myDataSet.Rows[0]["DOB"].ToString())).Date.ToString();
                lblGender.Content = myDataSet.Rows[0]["Gender"].ToString();
                lblMobileNo.Content = myDataSet.Rows[0]["MobileNo"].ToString();
                lblPlace.Content = myDataSet.Rows[0]["Place"].ToString();
                txtAddress.Content = myDataSet.Rows[0]["Address"].ToString();
                lblFatherName.Content = myDataSet.Rows[0]["FatherName"].ToString();
                lblMotherName.Content = myDataSet.Rows[0]["MotherName"].ToString();
                Age myAge = new Age((DateTime)(Convert.ToDateTime(myDataSet.Rows[0]["DOB"].ToString())).Date);
                lblAge.Content = myAge.Years.ToString() + " Years: " + myAge.Months.ToString() + " Months: " + myAge.Days.ToString() + " Days ";
            }
           
        }
        private void SetAppointmentInfo(DataTable myDataSet)
        {
            if (myDataSet.Rows.Count > 0)
            {
                txtReason.Text=myDataSet.Rows[0]["Reason"].ToString();
                dtDOA.SelectedDate = (DateTime)(Convert.ToDateTime(myDataSet.Rows[0]["DOA"].ToString())).Date;
                string strTimeSlot= myDataSet.Rows[0]["TimeSlot"].ToString();
                if (strTimeSlot == "6:10" || strTimeSlot == "6:20" || strTimeSlot == "6:30" || strTimeSlot == "6:40" || strTimeSlot == "6:50" || strTimeSlot == "7:00")
                {
                    cmbTimeSlot.SelectedIndex = 0;
                }
                else if (strTimeSlot == "7:10" || strTimeSlot == "7:20" || strTimeSlot == "7:30" || strTimeSlot == "7:40" || strTimeSlot == "7:50" || strTimeSlot == "8:00")
                {
                    cmbTimeSlot.SelectedIndex = 1;
                }         
                else if (strTimeSlot == "8:10" || strTimeSlot == "8:20" || strTimeSlot == "8:30" || strTimeSlot == "8:40" || strTimeSlot == "8:50" || strTimeSlot == "9:00")
                {
                    cmbTimeSlot.SelectedIndex = 2;
                }          
                lblTimeslot.Content = strTimeSlot;
                string[] tokens = strTimeSlot.ToString().Split(':');
                if (tokens[1] == "10")
                    btn10.IsEnabled = true;
                else if (tokens[1] == "20")
                    btn20.IsEnabled = true;
                else if(tokens[1] == "30")
                    btn30.IsEnabled = true;
                else if (tokens[1] == "40")
                    btn40.IsEnabled = true;
                else if (tokens[1] == "50")
                    btn50.IsEnabled = true;
                else if (tokens[1] == "00")
                    btn60.IsEnabled = true;
            }

        }

        private void EnableDisableTimeSlot()
        {
            if ((DateTime)dtDOA.SelectedDate == null)
                return;
            lblTimeslot.Content = "";
            List<string> lstBookTimeSlot = myDB.GetBookedTimeSlotList((DateTime)dtDOA.SelectedDate);
            if (cmbTimeSlot.SelectedIndex == 0)//6-7
            {
                btn10.Content = "6:10";
                if (lstBookTimeSlot.Any(str => str.Contains("6:10")))
                    btn10.IsEnabled = false;
                else
                    btn10.IsEnabled = true;

                btn20.Content = "6:20";
                if (lstBookTimeSlot.Any(str => str.Contains("6:20")))
                    btn20.IsEnabled = false;
                else
                    btn20.IsEnabled = true;

                btn30.Content = "6:30";
                if (lstBookTimeSlot.Any(str => str.Contains("6:30")))
                    btn30.IsEnabled = false;
                else
                    btn30.IsEnabled = true;

                btn40.Content = "6:40";
                if (lstBookTimeSlot.Any(str => str.Contains("6:40")))
                    btn40.IsEnabled = false;
                else
                    btn40.IsEnabled = true;

                btn50.Content = "6:50";
                if (lstBookTimeSlot.Any(str => str.Contains("6:50")))
                    btn50.IsEnabled = false;
                else
                    btn50.IsEnabled = true;

                btn60.Content = "7:00";
                if (lstBookTimeSlot.Any(str => str.Contains("7:00")))
                    btn60.IsEnabled = false;
                else
                    btn60.IsEnabled = true;
            }
            else if (cmbTimeSlot.SelectedIndex == 1)//7-8
            {
                btn10.Content = "7:10";
                if (lstBookTimeSlot.Any(str => str.Contains("7:10")))
                    btn10.IsEnabled = false;
                else
                    btn10.IsEnabled = true;

                btn20.Content = "7:20";
                if (lstBookTimeSlot.Any(str => str.Contains("7:20")))
                    btn20.IsEnabled = false;
                else
                    btn20.IsEnabled = true;

                btn30.Content = "7:30";
                if (lstBookTimeSlot.Any(str => str.Contains("7:30")))
                    btn30.IsEnabled = false;
                else
                    btn30.IsEnabled = true;

                btn40.Content = "7:40";
                if (lstBookTimeSlot.Any(str => str.Contains("7:40")))
                    btn40.IsEnabled = false;
                else
                    btn40.IsEnabled = true;

                btn50.Content = "7:50";
                if (lstBookTimeSlot.Any(str => str.Contains("7:50")))
                    btn50.IsEnabled = false;
                else
                    btn50.IsEnabled = true;

                btn60.Content = "8:00";
                if (lstBookTimeSlot.Any(str => str.Contains("8:00")))
                    btn60.IsEnabled = false;
                else
                    btn60.IsEnabled = true;
            }
            else//8-9
            {
                btn10.Content = "8:10";
                if (lstBookTimeSlot.Any(str => str.Contains("8:10")))
                    btn10.IsEnabled = false;
                else
                    btn10.IsEnabled = true;

                btn20.Content = "8:20";
                if (lstBookTimeSlot.Any(str => str.Contains("8:20")))
                    btn20.IsEnabled = false;
                else
                    btn20.IsEnabled = true;

                btn30.Content = "8:30";
                if (lstBookTimeSlot.Any(str => str.Contains("8:30")))
                    btn30.IsEnabled = false;
                else
                    btn30.IsEnabled = true;

                btn40.Content = "8:40";
                if (lstBookTimeSlot.Any(str => str.Contains("8:40")))
                    btn40.IsEnabled = false;
                else
                    btn40.IsEnabled = true;

                btn50.Content = "8:50";
                if (lstBookTimeSlot.Any(str => str.Contains("8:50")))
                    btn50.IsEnabled = false;
                else
                    btn50.IsEnabled = true;

                btn60.Content = "9:00";
                if (lstBookTimeSlot.Any(str => str.Contains("9:00")))
                    btn60.IsEnabled = false;
                else
                    btn60.IsEnabled = true;
            }
        }


        private void cmbTimeSlot_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableDisableTimeSlot();
        }

        private void btn10_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as Button).Content.ToString();
        }

        private void btn20_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as Button).Content.ToString();
        }

        private void btn30_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as Button).Content.ToString();
        }

        private void btn40_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as Button).Content.ToString();
        }

        private void btn50_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as Button).Content.ToString();
        }

        private void btn60_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as Button).Content.ToString();
        }

        private void btnBook_Click(object sender, RoutedEventArgs e)
        {
            DateTime dtDateOfBooking = DateTime.Today;
            DateTime dtDateOfAppointment = (DateTime)dtDOA.SelectedDate;
            if (txtReason.Text == "")
            {
                MessageBox.Show("Enter the Reason for appointment ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (dtDateOfBooking > dtDateOfAppointment)
            {
                MessageBox.Show("Date of appointment should be grater than Date of Booking", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (dtDateOfAppointment < DateTime.Today)
            {
                MessageBox.Show("Date of appointment should not be smaller than today ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (lblTimeslot.Content.ToString() == "")
            {
                MessageBox.Show("Select the Time slot for appointment ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }         
            string strTimeSlot = lblTimeslot.Content.ToString();
            if (myDB.UpdateAppointment(m_dtAppointment.Date,m_nRegNo, (DateTime)dtDOA.SelectedDate, strTimeSlot, txtReason.Text.ToString()))
            {
                MessageBox.Show("Appointment Updated", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid MR:NO /Already Book appointment for same day.Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        private void btnCancelApp_Click(object sender, RoutedEventArgs e)
        {
            CancelAppointment oCancel = new CancelAppointment();
            oCancel.ShowDialog();
            EnableDisableTimeSlot();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            //ClearAll();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
