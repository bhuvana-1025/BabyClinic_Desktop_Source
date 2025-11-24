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
    public class PatientInfoForAppointment
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Status { get; set; }
    }
    public partial class BookAppointmentForFrontOffice : Page
    {
        ConnectDB myDB = new ConnectDB();
        FilterControlStatus oFilter = new FilterControlStatus();
        DataTable dtReport = new DataTable();
        PatientInfoForAppointment m_selectedPatient = new PatientInfoForAppointment();
        AppointmentInfoForSelectedPatient m_selectedAppointment = new AppointmentInfoForSelectedPatient();
        Patient m_objPatient = new Patient();
        DateTime m_dtEditAppointmentSelectedDate = DateTime.Today;
        bool bEdit = false;
        string m_strTimeSlot = string.Empty;
        public BookAppointmentForFrontOffice()
        {
            InitializeComponent();
            cmbFilter.Items.Add("Register Number");
            cmbFilter.Items.Add("Patient Name");
            cmbFilter.Items.Add("Mobile Number");
            cmbFilter.Items.Add("Appointment");
            cmbFilter.SelectedIndex = 0;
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
            SetUpPatients();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetUpPatients();
            btnUpdate.IsEnabled = false;
            btnSave.IsEnabled = false;
            btnDelete.IsEnabled = false;
        }
        private void SetDataGrid(DataTable dt)
        {
            if (dtReport.Rows.Count > 0)
                dtReport.Rows.Clear();
            dtReport = dt;
            // ObservableCollection<PatientInfoForRevisit> collectionCaseHistory = new ObservableCollection<PatientInfoForRevisit>();
            var list = new PatientInfoForAppointment[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var item = new PatientInfoForAppointment
                {
                    SerialNo = i + 1,
                    RegNo = int.Parse(dt.Rows[i]["RegNo"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString(),
                    MobileNo = dt.Rows[i]["MobileNo"].ToString(),
                    Status = "Show"
                };
                list[i] = item;
            }
            this.DataContext = list;
            if (oFilter.m_RegNo == 0 && oFilter.m_MobileNo == "" && oFilter.m_PatientName == "")
            {
                RefreshFilterControl();
            }
        }

        public void SetUpPatients()
        {
            SetDataGrid(myDB.GetAllPatient());
        }

        private void CollapseAll()
        {
            stRegisterNo.Visibility = Visibility.Collapsed;
            stMobileNo.Visibility = Visibility.Collapsed;
            stPatientName.Visibility = Visibility.Collapsed;
            stAppointment.Visibility = Visibility.Collapsed;
            RefreshFilterControl();
        }
        private void RefreshFilterControl()
        {
            oFilter.m_MobileNo = string.Empty;
            oFilter.m_PatientName = string.Empty;
            oFilter.m_RegNo = 0;
            txtName.Content = "";
            txtPlace.Content = "";
            txtAge.Content = "";
            txtFatherName.Content = "";
            txtMotherName.Content = "";
            txtGender.Content = "";
            txtRegNo.Text = "";
            txtMobileNo.Text = "";
            txtPatientName.Text = "";
            cmbAppointment.SelectedIndex = -1;
            grd.SelectedIndex = -1;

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

        private void txtPatientName_TextChanged(object sender, TextChangedEventArgs e)
        {
            oFilter.m_PatientName = txtPatientName.Text;
            DataTable dt = myDB.FilterPatientInfo(oFilter);
            SetDataGrid(dt);
        }

        private void txtMobileNo_TextChanged(object sender, TextChangedEventArgs e)
        {
            oFilter.m_MobileNo = txtMobileNo.Text;
            DataTable dt = myDB.FilterPatientInfo(oFilter);
            SetDataGrid(dt);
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
        private void UpdatePatentInfo(int nRegNo)
        {
            m_objPatient = myDB.GetPatientInfo(nRegNo);
            txtGender.Content = m_objPatient.m_Gender;
            txtMotherName.Content = m_objPatient.m_MotherName;
            txtFatherName.Content = m_objPatient.m_FatherName;
            txtPlace.Content = m_objPatient.m_Place;
            txtName.Content = m_objPatient.m_PatientName;
            Age myAge = new Age((DateTime)m_objPatient.m_DOB.Date);
            txtAge.Content = myAge.Years.ToString() + "y " + myAge.Months.ToString() + "m " + myAge.Days.ToString() + "d / " + m_objPatient.m_Gender;
        }
        private void grd_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            m_selectedPatient = grd.SelectedItem as PatientInfoForAppointment;
            if (m_selectedPatient != null)
            {
                UpdatePatentInfo(m_selectedPatient.RegNo);
                SetAppointmentDataGrid();
                btnUpdate.IsEnabled = false;
                btnSave.IsEnabled = true;
                btnDelete.IsEnabled = false;
            }
                
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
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
            string strTimeSlot = lblTimeslot.Content.ToString() + " " + strDayMode;
            if (myDB.UpdateAppointment(m_dtEditAppointmentSelectedDate.Date, m_objPatient.m_RegNo, (DateTime)dtDOA.SelectedDate, strTimeSlot, txtReason.Text.ToString()))
            {
                MessageBox.Show("Appointment Updated successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                EnableDisableTimeSlot();
                SetAppointmentDataGrid();
                grdAppointment.SelectedIndex = -1;

                txtReason.Text = "";
                dtDOA.SelectedDate = DateTime.Today;
                m_dtEditAppointmentSelectedDate = DateTime.Today;
                cmbTimeSlot.SelectedIndex = 0;
                EnableDisableTimeSlot();
                lblTimeslot.Content = "";
                btnUpdate.IsEnabled = false;
                btnSave.IsEnabled = true;
                btnDelete.IsEnabled = false;
            }
            else
            {
                MessageBox.Show("Failed to update.Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

            }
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
            string strTimeSlot = lblTimeslot.Content.ToString() + " " + strDayMode;
            if (bEdit)
            {
                if (myDB.UpdateAppointment(m_dtEditAppointmentSelectedDate.Date, m_objPatient.m_RegNo, (DateTime)dtDOA.SelectedDate, strTimeSlot, txtReason.Text.ToString()))
                {
                    MessageBox.Show("Appointment Updated successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    EnableDisableTimeSlot();
                    SetAppointmentDataGrid();
                    grdAppointment.SelectedIndex = -1;

                    txtReason.Text = "";
                    dtDOA.SelectedDate = DateTime.Today;
                    m_dtEditAppointmentSelectedDate = DateTime.Today;
                    cmbTimeSlot.SelectedIndex = 0;
                    EnableDisableTimeSlot();
                    lblTimeslot.Content = "";
                    btnUpdate.IsEnabled = false;
                    btnSave.IsEnabled = true;
                    btnDelete.IsEnabled = false;
                }
                else
                {
                    MessageBox.Show("Failed to update.Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
            else
            {
                if (myDB.BookAppointment(m_objPatient.m_RegNo, m_objPatient.m_PatientName, dtDateOfBooking, (DateTime)dtDOA.SelectedDate, strTimeSlot, "Booked", txtReason.Text))
                {
                    MessageBox.Show("Appointment booked successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    EnableDisableTimeSlot();
                    grdAppointment.SelectedIndex = -1;

                    txtReason.Text = "";
                    dtDOA.SelectedDate = DateTime.Today;
                    m_dtEditAppointmentSelectedDate = DateTime.Today;
                    cmbTimeSlot.SelectedIndex = 0;
                    EnableDisableTimeSlot();
                    lblTimeslot.Content = "";
                    btnUpdate.IsEnabled = false;
                    btnSave.IsEnabled = true;
                    btnDelete.IsEnabled = false;
                }
                else
                {
                    MessageBox.Show("Invalid Register Number /Already Book appointment for same day.Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
           
            SetAppointmentDataGrid();
            bEdit = false;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            DateTime dtDateOfAppointment = (DateTime)dtDOA.SelectedDate;
            MessageBoxResult ret = MessageBox.Show("Do you want to cancel the selected Appointment", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (ret == MessageBoxResult.Cancel)
                return;
            if(myDB.CheckAlreadyBookAppointmentInSameDay(m_objPatient.m_RegNo, dtDateOfAppointment))
            {
                if (myDB.CancelAppointment(m_objPatient.m_RegNo, dtDateOfAppointment))
                {
                    MessageBox.Show("Appointment Deleted", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    SetAppointmentDataGrid();
                    grdAppointment.SelectedIndex = -1;

                    txtReason.Text = "";
                    dtDOA.SelectedDate = DateTime.Today;
                    m_dtEditAppointmentSelectedDate = DateTime.Today;
                    cmbTimeSlot.SelectedIndex = 0;
                    EnableDisableTimeSlot();
                    lblTimeslot.Content = "";
                    btnUpdate.IsEnabled = false;
                    btnSave.IsEnabled = true;
                    btnDelete.IsEnabled = false;
                }
            }
        }
           

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
        }

        private void dtDOA_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableDisableTimeSlot();
        }
        private void EnableDisableTimeSlot()
        {
            if ((DateTime)dtDOA.SelectedDate == null)
                return;
            lblTimeslot.Content = "";
            List<string> lstBookTimeSlot = myDB.GetBookedTimeSlotList((DateTime)dtDOA.SelectedDate);
            string strSelectedTimeSlot = (string)cmbTimeSlot.SelectedItem;
            if (strSelectedTimeSlot != null)
            {
                string strsubstringFirst = strSelectedTimeSlot.Substring(0, 2);
                int nTimeSlot = int.Parse(strsubstringFirst);
                string strDayMode = strSelectedTimeSlot.Substring(14, 2);

                btn10.Content = nTimeSlot.ToString() + ":10";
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

        private void cmbTimeSlot_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableDisableTimeSlot();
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

        private void SetAppointmentDataGrid()
        {
            DataTable dt = myDB.GetAppointmentHistoryFromRegNo(m_objPatient.m_RegNo);
            // var listAppointment = new AppointmentInfoForSelectedPatient[dt.Rows.Count];
            ObservableCollection<AppointmentInfoForSelectedPatient> collectionAppointment = new ObservableCollection<AppointmentInfoForSelectedPatient>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //var itemAppointment = new AppointmentInfoForSelectedPatient
                collectionAppointment.Add(new AppointmentInfoForSelectedPatient()
                {
                    SerialNo = i + 1,
                    dtDOA = Convert.ToDateTime(dt.Rows[i]["DOA"].ToString()),
                    dtDOB = Convert.ToDateTime(dt.Rows[i]["DOB"].ToString()),
                    TimeSlot = dt.Rows[i]["TimeSlot"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    Reason = dt.Rows[i]["Reason"].ToString(),
                });
               // listAppointment[i] = itemAppointment;
            }
            //grdAppointment.DataContext = listAppointment;
            grdAppointment.ItemsSource = collectionAppointment;
            grdAppointment.Items.Refresh();
        }

        private void grdAppointment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            m_selectedAppointment = grdAppointment.SelectedItem as AppointmentInfoForSelectedPatient;
            if (m_selectedAppointment != null)
            {
                m_dtEditAppointmentSelectedDate = m_selectedAppointment.dtDOA;
                SetAppointmentInfo(myDB.GetAppointmentInfo(m_objPatient.m_RegNo, m_dtEditAppointmentSelectedDate));
                EnableDisableTimeSlot();
                lblTimeslot.Content = m_selectedAppointment.TimeSlot;
                btnUpdate.IsEnabled = true;
                btnSave.IsEnabled = false;
                btnDelete.IsEnabled = true;
            }
                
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

        private void ResetAll()
        {
            oFilter.m_MobileNo = string.Empty;
            oFilter.m_PatientName = string.Empty;
            oFilter.m_RegNo = 0;
            txtName.Content = "";
            txtPlace.Content = "";
            txtAge.Content = "";
            txtFatherName.Content = "";
            txtMotherName.Content = "";
            txtGender.Content = "";
            txtRegNo.Text = "";
            txtMobileNo.Text = "";
            txtPatientName.Text = "";
            cmbAppointment.SelectedIndex = -1;
            grd.SelectedIndex = -1;
            grdAppointment.SelectedIndex = -1;
           
            txtReason.Text = "";
            dtDOA.SelectedDate = DateTime.Today;
            m_dtEditAppointmentSelectedDate= DateTime.Today;
            cmbTimeSlot.SelectedIndex = 0;
            EnableDisableTimeSlot();
            lblTimeslot.Content = "";

            if(grdAppointment.Items.Count>0)
            {
                grdAppointment.ItemsSource = null;
                grdAppointment.Items.Clear();
                grdAppointment.Items.Refresh();
               
            }
            m_selectedAppointment = null;
            btnUpdate.IsEnabled = false;
            btnSave.IsEnabled = false;
            btnDelete.IsEnabled = false;
            m_strTimeSlot = "";
        }

        private void EditAppointment(object sender, RoutedEventArgs e)
        {
            AppointmentInfoForSelectedPatient obj = ((FrameworkElement)sender).DataContext as AppointmentInfoForSelectedPatient;
            m_dtEditAppointmentSelectedDate = obj.dtDOA;
            SetAppointmentInfo(myDB.GetAppointmentInfo(m_objPatient.m_RegNo, m_dtEditAppointmentSelectedDate));
            EnableDisableTimeSlot();
            lblTimeslot.Content = m_strTimeSlot;
            bEdit = true;
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }

        private void grdAppointment_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
