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
namespace HospitalManagement.Pages
{
    public class AppointmentInfoForSelectedPatient
    {
        public int SerialNo { get; set; }
        public DateTime dtDOB { get; set; }
        public DateTime dtDOA { get; set; }
        public string TimeSlot { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
    }
    public partial class BookAppointmentForDoctor : Page
    {
        public string strName = string.Empty;
        int m_nRegNo = 0;
        string m_strName = string.Empty;
        DateTime dtEditAppointmentSelectedDate = DateTime.Today;
        string m_strTimeSlot = string.Empty;
        ConnectDB myDB = new ConnectDB();
        public BookAppointmentForDoctor(int nRegNo,string strName)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
            m_strName = strName;
            dtDOA.SelectedDate = DateTime.Today;
            cmbTimeSlot.Items.Add("08:00 - 09:00 AM");
            cmbTimeSlot.Items.Add("09:00 - 10:00 AM");
            cmbTimeSlot.Items.Add("10:00 - 11:00 AM");
            cmbTimeSlot.Items.Add("11:00 - 12:00 AM");
            cmbTimeSlot.Items.Add("12:00 - 01:00 PM");
            cmbTimeSlot.Items.Add("01:00 - 02:00 PM");
            cmbTimeSlot.Items.Add("02:00 - 03:00 PM");
            cmbTimeSlot.Items.Add("03:00 - 04:00 PM");
            cmbTimeSlot.Items.Add("04:00 - 05:00 PM");
            cmbTimeSlot.Items.Add("05:00 - 06:00 PM");
            cmbTimeSlot.Items.Add("06:00 - 07:00 PM");
            cmbTimeSlot.Items.Add("07:00 - 08:00 PM");
            cmbTimeSlot.Items.Add("08:00 - 09:00 PM");
            cmbTimeSlot.SelectedIndex = 0;
            btnUpdate.IsEnabled = false;
        }

   
        private void btn10_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as System.Windows.Controls.Primitives.ToggleButton).Content.ToString();
        }

        private void btn20_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as System.Windows.Controls.Primitives.ToggleButton).Content.ToString();
        }

        private void btn30_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as System.Windows.Controls.Primitives.ToggleButton).Content.ToString();
        }

        private void btn40_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as System.Windows.Controls.Primitives.ToggleButton).Content.ToString();
        }

        private void btn50_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as System.Windows.Controls.Primitives.ToggleButton).Content.ToString();
        }

        private void btn60_Click(object sender, RoutedEventArgs e)
        {
            lblTimeslot.Content = (e.Source as System.Windows.Controls.Primitives.ToggleButton).Content.ToString();
        }

        private void cmbTimeSlot_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableDisableTimeSlot();
        }

        private void EnableDisableTimeSlot()
        {
            if ((DateTime)dtDOA.SelectedDate == null)
                return;
            lblTimeslot.Content = "";
            List<string> lstBookTimeSlot = myDB.GetBookedTimeSlotList((DateTime)dtDOA.SelectedDate);

            string strSelectedTimeSlot =(string)cmbTimeSlot.SelectedItem;
            if(strSelectedTimeSlot != null)
            {
                string strsubstringFirst = strSelectedTimeSlot.Substring(0, 2);
                int nTimeSlot = int.Parse(strsubstringFirst);
                string strDayMode = strSelectedTimeSlot.Substring(14, 2);

                btn10.Content = nTimeSlot.ToString()+":10";
                string strVal10 = nTimeSlot.ToString() + ":10 " + strDayMode;
                if (lstBookTimeSlot.Any(str => str.Contains(strVal10)))
                    btn10.IsEnabled = false;
                else
                    btn10.IsEnabled = true;

                btn20.Content = nTimeSlot.ToString() + ":20";
                string strVal20 = nTimeSlot.ToString() + ":20 " + strDayMode;
                if (lstBookTimeSlot.Any(str => str.Contains(strVal20)))
                    btn20.IsEnabled = false;
                else
                    btn20.IsEnabled = true;

                btn30.Content = nTimeSlot.ToString() + ":30";
                string strVal30 = nTimeSlot.ToString() + ":30 " + strDayMode;
                if (lstBookTimeSlot.Any(str => str.Contains(strVal30)))
                    btn30.IsEnabled = false;
                else
                    btn30.IsEnabled = true;


                btn40.Content = nTimeSlot.ToString() + ":40";
                string strVal40 = nTimeSlot.ToString() + ":40 " + strDayMode;
                if (lstBookTimeSlot.Any(str => str.Contains(strVal40)))
                    btn40.IsEnabled = false;
                else
                    btn40.IsEnabled = true;

                btn50.Content = nTimeSlot.ToString() + ":50";
                string strVal50 = nTimeSlot.ToString() + ":50 " + strDayMode;
                if (lstBookTimeSlot.Any(str => str.Contains(strVal50)))
                    btn50.IsEnabled = false;
                else
                    btn50.IsEnabled = true;

                string strsubstringLast = strSelectedTimeSlot.Substring(8, 2);
                int nTimeSlotLast = int.Parse(strsubstringLast);
                btn60.Content = nTimeSlotLast.ToString() + ":00";
                string strVal60 = nTimeSlotLast.ToString() + ":00 " + strDayMode;
                if (lstBookTimeSlot.Any(str => str.Contains(strVal60)))
                    btn60.IsEnabled = false;
                else
                    btn60.IsEnabled = true;
            }
        }

       

        private void dtDOA_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableDisableTimeSlot();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            EnableDisableTimeSlot();
        }

        

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
        }

        private void SetDataGrid()
        {
            DataTable dt = myDB.GetAppointmentHistoryFromRegNo(m_nRegNo);
            var list = new AppointmentInfoForSelectedPatient[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var item = new AppointmentInfoForSelectedPatient
                {
                    SerialNo = i + 1,
                    dtDOA = Convert.ToDateTime(dt.Rows[i]["DOA"].ToString()),
                    dtDOB = Convert.ToDateTime(dt.Rows[i]["DOB"].ToString()),
                    TimeSlot = dt.Rows[i]["TimeSlot"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    Reason = dt.Rows[i]["Reason"].ToString(),
                };
                list[i] = item;
            }
            this.DataContext = list;
        }


        private void CancelAppointment(object sender, RoutedEventArgs e)
        {
            MessageBoxResult ret = MessageBox.Show("Do you want to cancel the selected Appointment", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (ret == MessageBoxResult.Cancel)
                return;
            AppointmentInfoForSelectedPatient obj = ((FrameworkElement)sender).DataContext as AppointmentInfoForSelectedPatient;
            dtEditAppointmentSelectedDate = obj.dtDOA;
            if (myDB.CancelAppointment(m_nRegNo, dtEditAppointmentSelectedDate))
            {
                MessageBox.Show("Appointment Deleted", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                SetDataGrid();
            }
        }

        private void EditAppointment(object sender, RoutedEventArgs e)
        {
            AppointmentInfoForSelectedPatient obj = ((FrameworkElement)sender).DataContext as AppointmentInfoForSelectedPatient;
            dtEditAppointmentSelectedDate = obj.dtDOA;
            SetAppointmentInfo(myDB.GetAppointmentInfo(m_nRegNo, dtEditAppointmentSelectedDate));
            EnableDisableTimeSlot();
            btnUpdate.IsEnabled = true;
            btnSave.IsEnabled = false;
            lblTimeslot.Content = m_strTimeSlot;

        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            btnUpdate.IsEnabled = false;
            DateTime dtDateOfBooking = DateTime.Today;
            DateTime dtDateOfAppointment = (DateTime)dtDOA.SelectedDate;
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
            string strDayMode = ((string)cmbTimeSlot.SelectedItem).Substring(14, 2);
            string strTimeSlot = lblTimeslot.Content.ToString() + " " + strDayMode;
            if (myDB.UpdateAppointment(dtEditAppointmentSelectedDate.Date, m_nRegNo, (DateTime)dtDOA.SelectedDate, strTimeSlot, txtReason.Text.ToString()))
            {
                MessageBox.Show("Appointment Updated successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                Reset();
                SetDataGrid();
            }
            else
            {
                MessageBox.Show("Failed to update.Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

            }
            btnSave.IsEnabled = true;
        }

        private void SetAppointmentInfo(DataTable myDataSet)
        {
            if (myDataSet.Rows.Count > 0)
            {
                txtReason.Text = myDataSet.Rows[0]["Reason"].ToString();
                dtDOA.SelectedDate = (DateTime)(Convert.ToDateTime(myDataSet.Rows[0]["DOA"].ToString())).Date;
                string strTimeSlot = myDataSet.Rows[0]["TimeSlot"].ToString();
                if (strTimeSlot == "8:10 AM" || strTimeSlot == "8:20 AM" || strTimeSlot == "8:30 AM" || strTimeSlot == "8:40 AM" || strTimeSlot == "8:50 AM" || strTimeSlot == "9:00 AM")
                {
                    cmbTimeSlot.SelectedIndex = 0;
                }
                else if (strTimeSlot == "9:10 AM" || strTimeSlot == "9:20 AM" || strTimeSlot == "9:30 AM" || strTimeSlot == "9:40 AM" || strTimeSlot == "9:50 AM" || strTimeSlot == "10:00 AM")
                {
                    cmbTimeSlot.SelectedIndex = 1;
                }
                else if (strTimeSlot == "10:10 AM" || strTimeSlot == "10:20 AM" || strTimeSlot == "10:30 AM" || strTimeSlot == "10:40 AM" || strTimeSlot == "10:50 AM" || strTimeSlot == "11:00 AM")
                {
                    cmbTimeSlot.SelectedIndex = 2;
                }
                else if (strTimeSlot == "11:10 AM" || strTimeSlot == "11:20 AM" || strTimeSlot == "11:30 AM" || strTimeSlot == "11:40 AM" || strTimeSlot == "11:50 AM" || strTimeSlot == "12:00 AM")
                {
                    cmbTimeSlot.SelectedIndex = 3;
                }
                else if (strTimeSlot == "12:10 PM" || strTimeSlot == "12:20 PM" || strTimeSlot == "12:30 PM" || strTimeSlot == "12:40 PM" || strTimeSlot == "12:50 PM" || strTimeSlot == "1:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 4;
                }
                else if (strTimeSlot == "1:10 PM" || strTimeSlot == "1:20 PM" || strTimeSlot == "1:30 PM" || strTimeSlot == "1:40 PM" || strTimeSlot == "1:50 PM" || strTimeSlot == "2:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 5;
                }
                else if (strTimeSlot == "2:10 PM" || strTimeSlot == "2:20 PM" || strTimeSlot == "2:30 PM" || strTimeSlot == "2:40 PM" || strTimeSlot == "2:50 PM" || strTimeSlot == "3:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 6;
                }
                else if (strTimeSlot == "3:10 PM" || strTimeSlot == "3:20 PM" || strTimeSlot == "3:30 PM" || strTimeSlot == "3:40 PM" || strTimeSlot == "3:50 PM" || strTimeSlot == "4:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 7;
                }
                else if (strTimeSlot == "4:10 PM" || strTimeSlot == "4:20 PM" || strTimeSlot == "4:30 PM" || strTimeSlot == "4:40 PM" || strTimeSlot == "4:50 PM" || strTimeSlot == "5:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 8;
                }
                else if (strTimeSlot == "5:10 PM" || strTimeSlot == "5:20 PM" || strTimeSlot == "5:30 PM" || strTimeSlot == "5:40 PM" || strTimeSlot == "5:50 PM" || strTimeSlot == "6:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 9;
                }
                else if (strTimeSlot == "6:10 PM" || strTimeSlot == "6:20 PM" || strTimeSlot == "6:30 PM" || strTimeSlot == "6:40 PM" || strTimeSlot == "6:50 PM" || strTimeSlot == "7:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 10;
                }
                else if (strTimeSlot == "7:10 PM" || strTimeSlot == "7:20 PM" || strTimeSlot == "7:30 PM" || strTimeSlot == "7:40 PM" || strTimeSlot == "7:50 PM" || strTimeSlot == "8:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 11;
                }
                else if (strTimeSlot == "8:10 PM" || strTimeSlot == "8:20 PM" || strTimeSlot == "8:30 PM" || strTimeSlot == "8:40 PM" || strTimeSlot == "8:50 PM" || strTimeSlot == "9:00 PM")
                {
                    cmbTimeSlot.SelectedIndex = 12;
                }
                string[] tokensString = strTimeSlot.ToString().Split(' ');
                lblTimeslot.Content = tokensString[0];
                string[] tokens = strTimeSlot.ToString().Split(':');
                string strMins = tokens[1].Substring(0, 2);
                if (strMins == "10")
                    btn10.IsEnabled = true;
                else if (strMins == "20")
                    btn20.IsEnabled = true;
                else if (strMins == "30")
                    btn30.IsEnabled = true;
                else if (strMins == "40")
                    btn40.IsEnabled = true;
                else if (strMins == "50")
                    btn50.IsEnabled = true;
                else if (strMins == "00")
                    btn60.IsEnabled = true;
                m_strTimeSlot = tokensString[0];
            }

        }
        private void Reset()
        {
            btnUpdate.IsEnabled = false;
            btnSave.IsEnabled = true;
            txtReason.Text = "";
            dtDOA.SelectedDate = DateTime.Today;
            cmbTimeSlot.SelectedIndex = 0;
            EnableDisableTimeSlot();
            lblTimeslot.Content = "";
            m_strTimeSlot = "";
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            Reset();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DateTime dtDateOfBooking = DateTime.Today;
            DateTime dtDateOfAppointment = (DateTime)dtDOA.SelectedDate;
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
            string strDayMode = ((string)cmbTimeSlot.SelectedItem).Substring(14, 2);
            string strTimeSlot = lblTimeslot.Content.ToString()+" "+strDayMode;
            if (myDB.BookAppointment(m_nRegNo, m_strName, dtDateOfBooking, (DateTime)dtDOA.SelectedDate, strTimeSlot, "Booked", txtReason.Text))
            {
                MessageBox.Show("Appointment booked successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                EnableDisableTimeSlot();
            }
            else
            {
                MessageBox.Show("Invalid Register Number /Already Book appointment for same day.Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

            }
            Reset();
            SetDataGrid();
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
