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
using System.Collections.ObjectModel;
namespace HospitalManagement.Pages
{
    public class PatientInfoForSearch
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Place { get; set; }
    }

    public partial class Search : Page
    {
        ConnectDB myDB = new ConnectDB();
        FilterControlStatus oFilter = new FilterControlStatus();
        DataTable dtReport = new DataTable();
        public Search()
        {
            InitializeComponent();
            cmbFilter.Items.Add("Register Number");
            cmbFilter.Items.Add("Patient Name");
            cmbFilter.Items.Add("Mobile Number");
            cmbFilter.Items.Add("Appointment");
            cmbFilter.SelectedIndex = 0;
            SetUpPatients();
        }
        private void SetDataGrid(DataTable dt)
        {
            if (dtReport.Rows.Count > 0)
                dtReport.Rows.Clear();
            dtReport = dt;
            ObservableCollection<PatientInfoForSearch> collectionSearch = new ObservableCollection<PatientInfoForSearch>();
            var list = new PatientInfoForSearch[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                collectionSearch.Add(new PatientInfoForSearch()
                {
                    SerialNo = i + 1,
                    RegNo = int.Parse(dt.Rows[i]["RegNo"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString(),
                    MobileNo = dt.Rows[i]["MobileNo"].ToString(),
                    Place= dt.Rows[i]["Place"].ToString()
                });
            }
            grd.ItemsSource = collectionSearch;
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
            SetDataGrid(myDB.FilterPatientInfo(oFilter));
        }

        private void txtMobileNo_TextChanged(object sender, TextChangedEventArgs e)
        {
            oFilter.m_MobileNo = txtMobileNo.Text;
            SetDataGrid(myDB.FilterPatientInfo(oFilter));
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

        private void ShowHideDetails(object sender, RoutedEventArgs e)
        {
            PatientInfoForSearch obj = ((FrameworkElement)sender).DataContext as PatientInfoForSearch;
            PatientViewForSearch pH = new PatientViewForSearch(obj.RegNo);
            pH.ShowDialog();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetUpPatients();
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

        private void ShowAppointment(object sender, RoutedEventArgs e)
        {
            PatientInfoForSearch obj = ((FrameworkElement)sender).DataContext as PatientInfoForSearch;
            AppointmentForSearch objAppointment= new AppointmentForSearch(obj.RegNo,obj.Name);
            objAppointment.ShowDialog();
        }

        private void ShowPayment(object sender, RoutedEventArgs e)
        {
            PatientInfoForSearch obj = ((FrameworkElement)sender).DataContext as PatientInfoForSearch;
            PaymentInfoForSearch objPayment = new PaymentInfoForSearch(obj.RegNo, obj.Name);
            objPayment.ShowDialog();
        }

        private void ShowDoctorPage(object sender, RoutedEventArgs e)
        {
            PatientInfoForSearch objSelectedPatient = ((FrameworkElement)sender).DataContext as PatientInfoForSearch;
            OPPatientInfo obj = new OPPatientInfo();
            obj.Name = objSelectedPatient.Name;
            obj.nRegNo = objSelectedPatient.RegNo;
            DoctorPageNew objDoctorPage = new DoctorPageNew(obj);
            objDoctorPage.ShowDialog();
        }

        private void BookAppointment(object sender, RoutedEventArgs e)
        {
            PatientInfoForSearch obj = ((FrameworkElement)sender).DataContext as PatientInfoForSearch;
            AppointmentForSearch objAppointment = new AppointmentForSearch(obj.RegNo, obj.Name);
            objAppointment.ShowDialog();
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
