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

using System.Data;
using Microsoft.Reporting.WinForms;
using HospitalManagement.Communication;
using System.Text.RegularExpressions;
using System.Net;
using System.Collections.ObjectModel;


namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for BillReportWindow.xaml
    /// </summary>
    public partial class BillReportWindow : Window
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        int m_nPaymentId = 0;
        string m_strBillNo = "";
        int m_nCurrPaidAmount = 0;
        public BillReportWindow(int nRegNo, int nPaymentId,string strBillNo,int nCurrPaidAmount)
        {
            m_nRegNo = nRegNo;
            m_nPaymentId = nPaymentId;
            m_strBillNo = strBillNo;
            m_nCurrPaidAmount = nCurrPaidAmount;
            InitializeComponent();
        }
        private int GetNetTotal(List<Medicine> lstMed,List<MiscellaneousItem> lstMisc)
        {
            int nTotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession == false)
                {
                    if(lstMed[i].bRejectByPatient == false)
                    {
                        if (lstMed[i].bBuyStatus == true && lstMed[i].bBill == false)
                        {
                            nTotal = nTotal + lstMed[i].Rate;

                        }
                    }
                   
                }
            }
            for (int i = 0; i < lstMisc.Count; i++)
            {
                if(lstMisc[i].bBill == false)
                    nTotal = nTotal + lstMisc[i].Rate;
            }
            return nTotal;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string strPath = System.IO.Directory.GetCurrentDirectory();
            List<Medicine> lstSelectedMed = new List<Medicine>();
            List<MiscellaneousItem> m_lstSelectedMisc = new List<MiscellaneousItem>();
            ReportDataSource reportDataSource = new ReportDataSource();

            DataTable dt = new DataTable();
            dt.Columns.Add("PatientName", typeof(string));
            dt.Columns.Add("MobileNo", typeof(string));
            dt.Columns.Add("DateOfBilling", typeof(string));
            dt.Columns.Add("InvoiceNo", typeof(string));

            DataTable dtPaymentInfo = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, m_nPaymentId);
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);
            int nNetTotal = 0;
            int nBalanceAmount = 0;
            bool bPWD = false;
            for (int i = 0; i < dtPaymentInfo.Rows.Count; i++)
            {
                dt.Rows.Add(objPatient.m_PatientName,
                objPatient.m_mobileNo,
                dtPaymentInfo.Rows[i]["PaidDate"].ToString(),m_strBillNo);
                if (dtPaymentInfo.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dtPaymentInfo.Rows[i]["Medicine"];
                    lstSelectedMed = myDB.DeserializeList<Medicine>(val);
                }
                if (dtPaymentInfo.Rows[i]["Miscellaneous"] != DBNull.Value)
                {
                    byte[] val = (byte[])dtPaymentInfo.Rows[i]["Miscellaneous"];
                    m_lstSelectedMisc = myDB.DeserializeList<MiscellaneousItem>(val);
                }
                if (dtPaymentInfo.Rows[i]["PaidStatus"].ToString() == "PWB")
                {
                    bPWD = true;
                    nNetTotal = m_nCurrPaidAmount;
                    nBalanceAmount = int.Parse(dtPaymentInfo.Rows[i]["BalanceAmount"].ToString());
                }
                else
                {
                    bPWD = false;
                    //nNetTotal = int.Parse(dtPaymentInfo.Rows[i]["PaidAmount"].ToString());
                    nNetTotal = GetNetTotal(lstSelectedMed, m_lstSelectedMisc);
                }
            }

            reportDataSource.Name = "BillInfoDataSet"; // Name of the DataSet we set in .rdlc
            reportDataSource.Value = dt;
            _reportViewer.LocalReport.ReportPath = strPath + "\\Report\\BillReport.rdlc"; // Path of the rdlc file
            _reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            _reportViewer.LocalReport.DataSources.Add(reportDataSource);

            DataTable dtParticulars = new DataTable();
            dtParticulars.Columns.Add("SlNo", typeof(int));
            dtParticulars.Columns.Add("ItemName", typeof(string));
            dtParticulars.Columns.Add("Quantity", typeof(string));
            dtParticulars.Columns.Add("RatePerItem", typeof(string));
            dtParticulars.Columns.Add("Total", typeof(string));
            dtParticulars.Columns.Add("NetTotal", typeof(string));
            int nRX = 1;
            if (bPWD == false)
            {
                for (int i = 0; i < lstSelectedMed.Count; i++)
                {
                    if (lstSelectedMed[i].bConcession == false)
                    {
                        if(lstSelectedMed[i].bRejectByPatient == false)
                        {
                            if (lstSelectedMed[i].bBuyStatus == true && lstSelectedMed[i].bBill == false)
                            {
                                dtParticulars.Rows.Add(nRX, lstSelectedMed[i].MedicineName, lstSelectedMed[i].Quantity.ToString(),
                                (lstSelectedMed[i].Rate / lstSelectedMed[i].Quantity).ToString(), lstSelectedMed[i].Rate.ToString(), nNetTotal.ToString());
                                nRX++;

                            }
                        }
                        
                    }
                }
                for (int i = 0; i < m_lstSelectedMisc.Count; i++)
                {
                    dtParticulars.Rows.Add(nRX, m_lstSelectedMisc[i].ItemName,"1",
                    m_lstSelectedMisc[i].Rate.ToString(), m_lstSelectedMisc[i].Rate.ToString(), nNetTotal.ToString());
                    nRX++;

                }
            }
            else
            {
                dtParticulars.Rows.Add(1, "Paid", "","", nNetTotal.ToString(), nNetTotal.ToString());
                dtParticulars.Rows.Add(2, "Balance", "", "", nBalanceAmount.ToString(), nNetTotal.ToString());
            }
               
            
            ReportDataSource reportMedicineDataSource = new ReportDataSource();
            reportMedicineDataSource.Name = "BillItemDataSet"; // Name of the DataSet we set in .rdlc
            reportMedicineDataSource.Value = dtParticulars;
            _reportViewer.LocalReport.ReportPath = strPath + "\\Report\\BillReport.rdlc"; // Path of the rdlc file
            _reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            _reportViewer.LocalReport.DataSources.Add(reportMedicineDataSource);

            _reportViewer.RefreshReport();
        }

        private void reportViewer_RenderingComplete(object sender, RenderingCompleteEventArgs e)
        {

        }
    }
}
