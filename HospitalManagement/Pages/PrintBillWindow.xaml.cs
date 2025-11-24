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
    /// Interaction logic for PrintBillWindow.xaml
    /// </summary>
    public partial class PrintBillWindow : Window
    {
        public int m_nRegNo = 0;
        ConnectDB myDB = new ConnectDB();
        public PrintBillWindow(int nRegNo)
        {
            m_nRegNo = nRegNo;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
        }
        private void SetDataGrid()
        {
            if (grd.Items.Count > 0)
            {
                grd.ItemsSource = null;
            }
            ObservableCollection<BillPrintData> collectionBillPrintData = new ObservableCollection<BillPrintData>();
            DataTable dt = myDB.GetBillPrintDataFromRegNo(m_nRegNo);

            var list = new BillPrintData[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                collectionBillPrintData.Add(new BillPrintData()
                {
                    RegNo = int.Parse( dt.Rows[i]["RegNo"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString(),
                    PaidDate = Convert.ToDateTime(dt.Rows[i]["PaidDate"].ToString()),
                    BillNo = dt.Rows[i]["BillNo"].ToString(),
                    PaymentId = int.Parse(dt.Rows[i]["PaymentId"].ToString()),
                    PaidAmount = int.Parse(dt.Rows[i]["PaidAmount"].ToString()),
                    BalanceAmount = int.Parse(dt.Rows[i]["BalanceAmount"].ToString()),
                    PaidStatus= dt.Rows[i]["PaidStatus"].ToString(),
                });
                
            }
            grd.ItemsSource = collectionBillPrintData;
            grd.Items.Refresh();

        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }

        private void GetBill(int nRegNo, int nPaymentId, string strBillNo, int nCurrPaidAmount)
        { 
            BillReportWindow rpt = new BillReportWindow(nRegNo, nPaymentId, strBillNo, nCurrPaidAmount);
            rpt.ShowDialog();
        }

        private void UpdateBillPaidMedicineStatus(int nPaymentId)
        {
            byte[] byteMisc = null;
            byte[] byteMed = null;
            List<Medicine> m_lstSelectedMed = new List<Medicine>();
            List<MiscellaneousItem> m_lstSelectedMisc = new List<MiscellaneousItem>();
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, nPaymentId);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    m_lstSelectedMed = myDB.DeserializeList<Medicine>(val);
                }
                if (dt.Rows[i]["Miscellaneous"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Miscellaneous"];
                    m_lstSelectedMisc = myDB.DeserializeList<MiscellaneousItem>(val);
                }

            }
            for (int i = 0; i < m_lstSelectedMed.Count; i++)
            {
                if (m_lstSelectedMed[i].bConcession == false)
                {
                    if (m_lstSelectedMed[i].bBuyStatus == true)
                    {
                        m_lstSelectedMed[i].bBill = true;

                    }
                }
            }

            for (int i = 0; i < m_lstSelectedMisc.Count; i++)
            {
                if (m_lstSelectedMisc[i].bConcession == false)
                {
                    if (m_lstSelectedMisc[i].bBuyStatus == true)
                    {
                        m_lstSelectedMisc[i].bBill = true;

                    }
                }
            }
            byteMed = myDB.SerializeList<Medicine>(m_lstSelectedMed);
            byteMisc = myDB.SerializeList<MiscellaneousItem>(m_lstSelectedMisc);
            bool bVal = myDB.UpdateMedicineBillStatusToPayment(nPaymentId, byteMed, byteMisc);
            bool b = myDB.UpdateMedicineBillStatusToCaseHistory(nPaymentId.ToString(), byteMed);
        }
        private void BillPrint(object sender, RoutedEventArgs e)
        {
            BillPrintData selectedItem = ((FrameworkElement)sender).DataContext as BillPrintData;
            if (selectedItem != null)
            {
                GetBill(selectedItem.RegNo, selectedItem.PaymentId, selectedItem.BillNo, selectedItem.PaidAmount);
                if (selectedItem.PaidStatus == "Paid")
                    UpdateBillPaidMedicineStatus(selectedItem.PaymentId);
                myDB.DeleteBillPrintData(m_nRegNo, selectedItem.BillNo);
                SetDataGrid();
            }
            
        }
    }
}
