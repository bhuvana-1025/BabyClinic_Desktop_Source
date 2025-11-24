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
    /// Interaction logic for PrintPrescriptionWindow.xaml
    /// </summary>
    public partial class PrintPrescriptionWindow : Window
    {

        public int m_nRegNo = 0;
        ConnectDB myDB = new ConnectDB();
        public PrintPrescriptionWindow(int nRegNo)
        {
            m_nRegNo = nRegNo;
            InitializeComponent();
        }
        private void SetDataGrid()
        {
            if (grd.Items.Count > 0)
            {
                grd.ItemsSource = null;
            }
            ObservableCollection<PrescriptionPrintData> collectionPrescriptionPrintData = new ObservableCollection<PrescriptionPrintData>();
            DataTable dt = myDB.GetPrescriptionPrintDataFromRegNo(m_nRegNo);

            var list = new PrescriptionPrintData[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string strMainComplaint = myDB.GetMainComplaint(int.Parse(dt.Rows[i]["CaseId"].ToString()));
                collectionPrescriptionPrintData.Add(new PrescriptionPrintData()
                {
                    RegNo = int.Parse(dt.Rows[i]["RegNo"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString(),
                    ConsultDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()),
                    PaymentId = int.Parse(dt.Rows[i]["Id"].ToString()),
                    MainComplaint= strMainComplaint,
                    caseId= int.Parse(dt.Rows[i]["CaseId"].ToString()),
                });

            }
            grd.ItemsSource = collectionPrescriptionPrintData;
            grd.Items.Refresh();

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
        }

        private void UpdateCaseHistory(int nRegNo,int nCaseId)
        {
            List<Medicine> lstCaseHistoryMedicine = new List<Medicine>();
            DataTable dt = myDB.GetCaseHistoryFromCaseId(nRegNo, nCaseId);
            if (dt.Rows[0]["Medicine"] != DBNull.Value)
            {
                byte[] val = (byte[])dt.Rows[0]["Medicine"];
                lstCaseHistoryMedicine = myDB.DeserializeList<Medicine>(val);
            }
            for (int i = 0; i < lstCaseHistoryMedicine.Count; i++)
            {
                if (lstCaseHistoryMedicine[i].MedicineName != "Consultation")
                {
                    if (lstCaseHistoryMedicine[i].bPrescription == false)
                    {
                        lstCaseHistoryMedicine[i].bPrescription = true;
                    }
                }
            }
            byte[] byteMed = myDB.SerializeList<Medicine>(lstCaseHistoryMedicine);
            myDB.UpdateMedicineToCaseHistoryForPrescription(nCaseId, byteMed);
        }
        private void PrescriptionPrint(object sender, RoutedEventArgs e)
        {
            PrescriptionPrintData selectedItem = ((FrameworkElement)sender).DataContext as PrescriptionPrintData;
            if (selectedItem != null)
            {
                ReportWindow rpt = new ReportWindow(m_nRegNo, selectedItem.PaymentId, true);
                rpt.ShowDialog();
                myDB.UpdatePrescriptionIssuedStatusToPayment(m_nRegNo, selectedItem.PaymentId, "true");
                SetDataGrid();
                UpdateCaseHistory(m_nRegNo, selectedItem.caseId);
            }        
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
