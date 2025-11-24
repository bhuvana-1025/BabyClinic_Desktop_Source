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
using System.Windows.Shapes;

using HospitalManagement.Communication;
using System.Data;
using System.Net;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for AppointmentHistory.xaml
    public class BookingAppointmentHistory
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public DateTime dtDOB { get; set; }
        public DateTime dtDOA { get; set; }
        public string Name { get; set; }
        public string TimeSlot { get; set; }
        public string Reason { get; set;}
        public string Status { get; set; }
        public bool bEnable { get; set; }
    }
    public partial class AppointmentHistory : Page
    {
        ConnectDB myDB = new ConnectDB();
        public AppointmentHistory()
        {
            InitializeComponent();
        }
        private void SetDataGrid()
        {
            DataTable dt = myDB.GetAppointmentHistory();
            bool bEnableButton = true;
            var list = new BookingAppointmentHistory[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Status"].ToString() == "Close")
                {
                    bEnableButton = false;
                }
                else
                    bEnableButton = true;
                var item = new BookingAppointmentHistory
                {
                    SerialNo = i + 1,
                    RegNo = int.Parse(dt.Rows[i]["RegNo"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString(),
                    dtDOA = Convert.ToDateTime(dt.Rows[i]["DOA"].ToString()),
                    dtDOB = Convert.ToDateTime(dt.Rows[i]["DOB"].ToString()),
                    TimeSlot= dt.Rows[i]["TimeSlot"].ToString(),
                    Status = dt.Rows[i]["Status"].ToString(),
                    Reason= dt.Rows[i]["Reason"].ToString(),
                    bEnable=bEnableButton
                };
                list[i] = item;
            }
            this.DataContext = list;
        }
       
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
        }

      
        private void ShowHideDetails(object sender, RoutedEventArgs e)
        {
            BookingAppointmentHistory obj = ((FrameworkElement)sender).DataContext as BookingAppointmentHistory;
            PatientViewForSearch pH = new PatientViewForSearch(obj.RegNo);
            pH.ShowDialog();
            //Display newPage = new Display(obj.RegNo);
            //newPage.ShowDialog();
        }

        private void EditAppointment(object sender, RoutedEventArgs e)
        {
            BookingAppointmentHistory obj = ((FrameworkElement)sender).DataContext as BookingAppointmentHistory;
            Appointment_Modify editPage = new Appointment_Modify(obj.RegNo, obj.dtDOA);
            editPage.ShowDialog();
            SetDataGrid();
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
