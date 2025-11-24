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
using System.Collections.ObjectModel;
namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for FeesPaymentInfo.xaml
    public class AccountHistoryView
    {
        public int SerialNo { get; set; }
        public string RegNo { get; set; }
        public string PatientName { get; set; }
        public string PaidDate { get; set; }
        public int Medicine { get; set; }
        public int Consultation { get; set; }
        public int Miscellaneous { get; set; }
        public int BalancePaid { get; set; }
        public int Balance { get; set; }
        public string Status { get; set; }
        public int PaidAmount { get; set; }
    }
    public partial class Account : Page
    {
        ConnectDB myDB = new ConnectDB();
        public Account()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dtFrom.SelectedDate = DateTime.Today;
            dtTo.SelectedDate = DateTime.Today;
            SetDataGrid();
        }

        private void dtFrom_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtTo.SelectedDate == null || dtFrom.SelectedDate == null)
                return;
            DateTime from = dtFrom.SelectedDate.Value.Date;
            DateTime to = dtTo.SelectedDate.Value.Date;
            if (from > to)
            {
                MessageBox.Show("To Date should be greater than from Date", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            SetDataGrid();
        }

        private void dtTo_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtTo.SelectedDate == null || dtFrom.SelectedDate == null)
                return;
            DateTime from = dtFrom.SelectedDate.Value.Date;
            DateTime to = dtTo.SelectedDate.Value.Date;
            if (from > to)
            {
                MessageBox.Show("To Date should be greater than from Date", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            SetDataGrid();
        }

       
        private void SetDataGrid()
        {
            ObservableCollection<AccountHistoryView> collectionCaseHistory = new ObservableCollection<AccountHistoryView>();
            if (dtTo.SelectedDate == null || dtFrom.SelectedDate == null)
                return;
            DataTable dt = myDB.GetAccountHistory(dtFrom.SelectedDate.Value.Date, dtTo.SelectedDate.Value.Date);
            int nTotal = 0;
            int nTotalMedicine = 0;
            int nTotalBalance = 0;
            int nTotalConsultation = 0;
            int nTotalMiscItem = 0;
            int nTotalBalancePaid = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                collectionCaseHistory.Add(new AccountHistoryView()
                {
                    SerialNo = i + 1,
                    RegNo = dt.Rows[i]["RegNo"].ToString(),
                    PatientName = dt.Rows[i]["Name"].ToString(),
                    PaidDate = dt.Rows[i]["PaidDate"].ToString(),
                    Medicine = int.Parse(dt.Rows[i]["Medicine"].ToString()),
                    Consultation = int.Parse(dt.Rows[i]["Consultation"].ToString()),
                    Balance = int.Parse(dt.Rows[i]["Balance"].ToString()),
                    Status = dt.Rows[i]["PaidStatus"].ToString(),
                    Miscellaneous= int.Parse(dt.Rows[i]["Miscellaneous"].ToString()),
                    BalancePaid= int.Parse(dt.Rows[i]["BalancePaid"].ToString()),
                    PaidAmount= int.Parse(dt.Rows[i]["PaidAmount"].ToString())
                });
                nTotalMedicine = nTotalMedicine + int.Parse(dt.Rows[i]["Medicine"].ToString());
                nTotalBalance = nTotalBalance + int.Parse(dt.Rows[i]["Balance"].ToString());
                nTotalConsultation = nTotalConsultation + int.Parse(dt.Rows[i]["Consultation"].ToString());
                nTotalMiscItem= nTotalMiscItem+ int.Parse(dt.Rows[i]["Miscellaneous"].ToString());
                nTotalBalancePaid= nTotalBalancePaid+ int.Parse(dt.Rows[i]["BalancePaid"].ToString());
                nTotal = nTotal + int.Parse(dt.Rows[i]["PaidAmount"].ToString());
            }
         
            grd.ItemsSource = collectionCaseHistory;
            lblTotal.Content = nTotal.ToString();
            lblBalance.Content = nTotalBalance.ToString();
            lblConsultation.Content = nTotalConsultation.ToString();
            lblMedicine.Content = nTotalMedicine.ToString();
            lblMiscItem.Content = nTotalMiscItem.ToString();
            lblBalancePaid.Content = nTotalBalancePaid.ToString();
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
