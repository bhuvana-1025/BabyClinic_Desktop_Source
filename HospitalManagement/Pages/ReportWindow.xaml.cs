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
    /// Interaction logic for ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        DateTime m_dtConsultDate = DateTime.Now.Date;
        int m_nPaymentId = 0;
        bool m_bPaymentGateway = false;
        public ReportWindow(int nRegNo,int nPaymentId,bool bPaymentGateway)
        {
            m_nRegNo = nRegNo;
            m_nPaymentId = nPaymentId;
            m_bPaymentGateway = bPaymentGateway;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string strPath = System.IO.Directory.GetCurrentDirectory();
            List<Medicine> lstSelectedMed = new List<Medicine>();
            int nCaseId = myDB.GetCaseIdFromPaymentId(m_nRegNo, m_nPaymentId.ToString());
            DataTable dtCaseHistory = myDB.GetCaseHistoryFromCaseId(m_nRegNo, nCaseId);
            DataTable dtMedicinePaymentHistory = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, m_nPaymentId);
            ReportDataSource reportDataSource = new ReportDataSource();
    
            DataTable dt = new DataTable();
            dt.Columns.Add("RegNo", typeof(int));
            dt.Columns.Add("DateOfConsulting", typeof(string));
            dt.Columns.Add("MainComplaint", typeof(string));
            dt.Columns.Add("SubComplaint", typeof(string));
            dt.Columns.Add("Height", typeof(string));
            dt.Columns.Add("Weight", typeof(string));
            dt.Columns.Add("HC", typeof(string));
            dt.Columns.Add("PatientName", typeof(string));
            dt.Columns.Add("PatientAge", typeof(string));
            dt.Columns.Add("HFA", typeof(string));
            dt.Columns.Add("WFA", typeof(string));
            dt.Columns.Add("HCFA", typeof(string));

            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);
            Age myAge = new Age((DateTime)objPatient.m_DOB.Date);
            string strAge = myAge.Years.ToString() + "y " + myAge.Months.ToString() + "m " + myAge.Days.ToString() + "d / "+ objPatient.m_Gender;
            for (int i =0; i < dtCaseHistory.Rows.Count; i++)
            {
                string strHCFA= myDB.GetHCFA((Convert.ToDateTime(dtCaseHistory.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dtCaseHistory.Rows[i]["HeadCir"].ToString()), 1), objPatient.m_Gender);
                string strHFA = myDB.GetHFA((Convert.ToDateTime(dtCaseHistory.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dtCaseHistory.Rows[i]["Height"].ToString()), 1), objPatient.m_Gender);
                string strWFA = myDB.GetWFA((Convert.ToDateTime(dtCaseHistory.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dtCaseHistory.Rows[i]["Width"].ToString()), 1), objPatient.m_Gender);
                dt.Rows.Add(int.Parse(dtCaseHistory.Rows[i]["RegNo"].ToString()),
                    dtCaseHistory.Rows[i]["ConsultDate"].ToString(),
                    dtCaseHistory.Rows[i]["MainComment"].ToString(),
                    dtCaseHistory.Rows[i]["SubComment"].ToString(),
                    dtCaseHistory.Rows[i]["Height"].ToString() + " cm",
                    dtCaseHistory.Rows[i]["Width"].ToString() + " Kg",
                    dtCaseHistory.Rows[i]["HeadCir"].ToString() +" cm",
                    objPatient.m_PatientName,strAge, strHFA, strWFA, strHCFA);             
            }

            if (dtMedicinePaymentHistory.Rows.Count > 0)
            {
                for (int count = 0; count < dtMedicinePaymentHistory.Rows.Count; count++)
                {
                    if (dtMedicinePaymentHistory.Rows[count]["Medicine"] != DBNull.Value)
                    {
                        byte[] val = (byte[])dtMedicinePaymentHistory.Rows[count]["Medicine"];
                        lstSelectedMed = myDB.DeserializeList<Medicine>(val);
                    }
                }
            }

            reportDataSource.Name = "PatientDataSet"; // Name of the DataSet we set in .rdlc
            reportDataSource.Value = dt;
            _reportViewer.LocalReport.ReportPath = strPath+"\\Report\\PatientReport.rdlc"; // Path of the rdlc file
            _reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            _reportViewer.LocalReport.DataSources.Add(reportDataSource);

            DataTable dtMedicine = new DataTable();
            dtMedicine.Columns.Add("SlNo", typeof(int));
            dtMedicine.Columns.Add("MedicineName", typeof(string));
            dtMedicine.Columns.Add("Quantity", typeof(string));
            dtMedicine.Columns.Add("Frequency", typeof(string));
            dtMedicine.Columns.Add("Duration", typeof(string));
            dtMedicine.Columns.Add("Notes", typeof(string));


            if(lstSelectedMed.Count >0)
            {
                if(m_bPaymentGateway)
                {
                    int nRX = 1;
                    for (int i = 0; i < lstSelectedMed.Count; i++)
                    {
                        if (lstSelectedMed[i].MedicineName != "Consultation")
                        {
                            if (lstSelectedMed[i].bPrescription == false)
                            {
                                dtMedicine.Rows.Add(nRX, lstSelectedMed[i].MedicineName, lstSelectedMed[i].Quantity,
                                lstSelectedMed[i].Frequency, lstSelectedMed[i].Duration, lstSelectedMed[i].Notes);
                                nRX++;
                                lstSelectedMed[i].bPrescription =true;
                            }
                        }
                    }
                    byte[] byteMed = myDB.SerializeList<Medicine>(lstSelectedMed);
                    myDB.UpdateMedicinePrescriptionStatusToPayment(m_nPaymentId, byteMed);
                }
                else
                {
                    int nRX = 1;
                    for (int i = 0; i < lstSelectedMed.Count; i++)
                    {
                        if (lstSelectedMed[i].MedicineName != "Consultation")
                        {
                            dtMedicine.Rows.Add(nRX, lstSelectedMed[i].MedicineName, lstSelectedMed[i].Quantity,
                            lstSelectedMed[i].Frequency, lstSelectedMed[i].Duration, lstSelectedMed[i].Notes);
                            nRX++;
                        }
                    }
                }
                
            }
            ReportDataSource reportMedicineDataSource = new ReportDataSource();
            reportMedicineDataSource.Name = "MedicineDataset"; // Name of the DataSet we set in .rdlc
            reportMedicineDataSource.Value = dtMedicine;
            _reportViewer.LocalReport.ReportPath = strPath + "\\Report\\PatientReport.rdlc"; // Path of the rdlc file
            _reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            _reportViewer.LocalReport.DataSources.Add(reportMedicineDataSource);



            DataTable dtAnthropometric = new DataTable();
            dtAnthropometric.Columns.Add("Ages", typeof(int));
            dtAnthropometric.Columns.Add("Weight", typeof(float));
            dtAnthropometric.Columns.Add("Height", typeof(float));
            dtAnthropometric.Columns.Add("HeadCircumference", typeof(float));
            dtAnthropometric.Columns.Add("fWeight", typeof(float));
            dtAnthropometric.Columns.Add("fHeight", typeof(float));
            dtAnthropometric.Columns.Add("fHeadCircumference", typeof(float));

            DataTable dtCaseHistoryAnthropometric = myDB.GetCaseHistoryFromRegNo(m_nRegNo);
            string strValWeight = string.Empty;
            string strValHeight = string.Empty;
            string strValHeadCir = string.Empty;
            float fValWeight = 0;
            float fValHeight = 0;
            float fValHeadCir = 0;
            float fWeight = 0;
            float fHeight = 0;
            float fHeadCir = 0;
            for (int i=0;i< dtCaseHistoryAnthropometric.Rows.Count;i++)
            {
                int nDays = (Convert.ToDateTime(dtCaseHistoryAnthropometric.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days;

                strValWeight = myDB.GetWFA((Convert.ToDateTime(dtCaseHistoryAnthropometric.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dtCaseHistoryAnthropometric.Rows[i]["Width"].ToString()), 1), objPatient.m_Gender);
                fValWeight = GetSendinal(strValWeight);

                strValHeight = myDB.GetHFA((Convert.ToDateTime(dtCaseHistoryAnthropometric.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dtCaseHistoryAnthropometric.Rows[i]["Height"].ToString()), 1), objPatient.m_Gender);
                fValHeight = GetSendinal(strValHeight);

                strValHeadCir = myDB.GetHCFA((Convert.ToDateTime(dtCaseHistoryAnthropometric.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dtCaseHistoryAnthropometric.Rows[i]["HeadCir"].ToString()), 1), objPatient.m_Gender);
                fValHeadCir = GetSendinal(strValHeadCir);

                fWeight = float.Parse(dtCaseHistoryAnthropometric.Rows[i]["Width"].ToString());
                fHeight = float.Parse(dtCaseHistoryAnthropometric.Rows[i]["Height"].ToString());
                fHeadCir = float.Parse(dtCaseHistoryAnthropometric.Rows[i]["HeadCir"].ToString());
                dtAnthropometric.Rows.Add(nDays, fValWeight,fValHeight,fValHeadCir, fWeight, fHeight, fHeadCir);
            }
            
            ReportDataSource reportAnthropometricDataSource = new ReportDataSource();
            reportAnthropometricDataSource.Name = "AnthropometricDataset"; // Name of the DataSet we set in .rdlc
            reportAnthropometricDataSource.Value = dtAnthropometric;
            _reportViewer.LocalReport.ReportPath = strPath + "\\Report\\PatientReport.rdlc"; // Path of the rdlc file
            _reportViewer.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            _reportViewer.LocalReport.DataSources.Add(reportAnthropometricDataSource);

            _reportViewer.RefreshReport();
        }

    

        public float GetSendinal(string strStatus)
        {
            float fRet = 0;
            if (strStatus == "< -4")
                fRet = -5;
            else if (strStatus == "-4")
                fRet = -4;
            else if (strStatus == "-4 to -3")
                fRet = -3.5f;
            else if (strStatus == "-3")
                fRet = -3;
            else if (strStatus == "-3 to -2")
                fRet = -2.5f;
            else if (strStatus == "-2")
                fRet = -2;
            else if (strStatus == "-2 to -1")
                fRet = -1.5f;
            else if (strStatus == "-1")
                fRet = -1;
            else if (strStatus == "-1 to 0")
                fRet = -0.5f;
            else if (strStatus == "0")
                fRet = 0;
            else if (strStatus == "0 to 1")
                fRet = 0.5f;
            else if (strStatus == "1")
                fRet = 1;
            else if (strStatus == "1 to 2")
                fRet = 1.5f;
            else if (strStatus == "2")
                fRet = 2;
            else if (strStatus == "2 to 3")
                fRet = 2.5f;
            else if (strStatus == "3")
                fRet = 3;
            else if (strStatus == "3 to 4")
                fRet = 3.5f;
            else if (strStatus == "4")
                fRet = 4;
            else if (strStatus == "> 4")
                fRet = 5;
            else if (strStatus == "NA")
                fRet = 6;

            return fRet;
        }

        private void reportViewer_RenderingComplete(object sender, RenderingCompleteEventArgs e)
        {

        }
    }
}
