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
using System.Text.RegularExpressions;
using System.Data;
using System.Net;
using System.Collections.ObjectModel;

using System.Windows.Controls.DataVisualization.Charting;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for PatientHistory.xaml
    /// </summary>
    public partial class PatientViewForSearch : Window
    {
        ConnectDB myDB = new ConnectDB();
        FilterControlStatus oFilter = new FilterControlStatus();
        int m_nRegNo = 0;
        List<string> lstComments = new List<string>();
        DateTime selectedDate = DateTime.Today.Date;
        int nSelectedCaseId = 0;
        List<Medicine> lstSelectedMed = new List<Medicine>();
        public PatientViewForSearch(int nRegNo)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            oFilter.m_MobileNo = string.Empty;
            oFilter.m_PatientName = string.Empty;
            oFilter.m_RegNo = m_nRegNo;
            SetPatientInfo(myDB.GetPatientInfoForView(oFilter));
            SetDataGrid();
            datagrid.SelectedIndex = 0;
            LoadSDMeasurementsVsAgeData();
        }

        private void SetDataGrid()
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);
            ObservableCollection<CaseHistoryForGrid> collectionCaseHistory = new ObservableCollection<CaseHistoryForGrid>();
            DataTable dt = myDB.GetCaseHistoryFromRegNo(m_nRegNo);

            var list = new CaseHistoryForGrid[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                collectionCaseHistory.Add(new CaseHistoryForGrid()
                {
                    SerialNo = i + 1,
                    MainComplaint = dt.Rows[i]["MainComment"].ToString(),
                    DateOfConsulting = dt.Rows[i]["ConsultDate"].ToString(),
                    SubComplaint = dt.Rows[i]["SubComment"].ToString(),
                    Height = decimal.Parse(dt.Rows[i]["Height"].ToString()),
                    Weight = decimal.Parse(dt.Rows[i]["Width"].ToString()),
                    HC = decimal.Parse(dt.Rows[i]["HeadCir"].ToString()),
                    WFA = myDB.GetWFA((Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dt.Rows[i]["Width"].ToString()), 1), objPatient.m_Gender),
                    HFA = myDB.GetHFA((Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dt.Rows[i]["Height"].ToString()), 1), objPatient.m_Gender),
                    HCFA = myDB.GetHCFA((Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dt.Rows[i]["HeadCir"].ToString()), 1), objPatient.m_Gender),
                    CaseId=int.Parse(dt.Rows[i]["CaseId"].ToString())
                });
                lstComments.Add(dt.Rows[i]["SubComment"].ToString());
            }
            datagrid.ItemsSource = collectionCaseHistory;
        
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
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Run_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void Run_MouseEnter(object sender, MouseEventArgs e)
        {
            Run textBlock = (sender as Run);
            CaseHistoryForGrid datacontext = textBlock.DataContext as CaseHistoryForGrid;
        }


        private void datagrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CaseHistoryForGrid selectedVal = datagrid.SelectedItem as CaseHistoryForGrid;
            FillControls(selectedVal);
            
        }


        public void FillControls(CaseHistoryForGrid objCaseHistory)
        {
            selectedDate = Convert.ToDateTime(objCaseHistory.DateOfConsulting);
            nSelectedCaseId = objCaseHistory.CaseId;
            DataTable dt = myDB.GetCaseHistoryFromCaseId(oFilter.m_RegNo, nSelectedCaseId);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                txtComments.Text = dt.Rows[i]["SubComment"].ToString();
                txtHeight.Text= dt.Rows[i]["Height"].ToString();
                txtWeight.Text = dt.Rows[i]["Width"].ToString();
                txtHeadCir.Text = dt.Rows[i]["HeadCir"].ToString();
                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    lstSelectedMed = myDB.DeserializeList<Medicine>(val);
                    LoadDataGrid(lstSelectedMed);
                }
                else
                {
                    this.dataGridMed.ItemsSource = null;
                    dataGridMed.Items.Refresh();
                }
            }
        }
        private void LoadDataGrid(List<Medicine> lstMedicine)
        {
            this.dataGridMed.ItemsSource = null;
            ObservableCollection<Medicine> collectionMedicine = new ObservableCollection<Medicine>();
            for (int i = 0; i < lstMedicine.Count; i++)
            {
                collectionMedicine.Add(new Medicine()
                {
                    SlNo = i + 1,
                    MedicineName = lstMedicine[i].MedicineName,
                    Quantity = lstMedicine[i].Quantity,
                    bBuyStatus = lstMedicine[i].bBuyStatus,
                    bBill= lstMedicine[i].bBill,
                    bRejectByPatient= lstMedicine[i].bRejectByPatient,
                    bPrescription= lstMedicine[i].bPrescription,
                    bConcession = lstMedicine[i].bConcession,
                    Frequency = lstMedicine[i].Frequency,
                    Duration = lstMedicine[i].Duration,
                    Notes = lstMedicine[i].Notes,
                    bAddedByNurse = lstMedicine[i].bAddedByNurse,
                });
            }
            dataGridMed.ItemsSource = collectionMedicine;
            dataGridMed.Items.Refresh();
            
        }

        private void LoadSDMeasurementsVsAgeData()
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);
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

            List<KeyValuePair<int, float>> lstObjHeight= new List<KeyValuePair<int, float>>();
            List<KeyValuePair<int, float>> lstObjWeight = new List<KeyValuePair<int, float>>();
            List<KeyValuePair<int, float>> lstObjHC = new List<KeyValuePair<int, float>>();
            for (int i = 0; i < dtCaseHistoryAnthropometric.Rows.Count; i++)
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

                KeyValuePair<int, float> valHeight = new KeyValuePair<int, float>(nDays, fValHeight);
                lstObjHeight.Add(valHeight);
                KeyValuePair<int, float> valWeight = new KeyValuePair<int, float>(nDays, fValWeight);
                lstObjWeight.Add(valWeight);
                KeyValuePair<int, float> valHC = new KeyValuePair<int, float>(nDays, fValHeadCir);
                lstObjHC.Add(valHC);
            }

             ((LineSeries)mcSDChart.Series[0]).ItemsSource = lstObjHeight;
             ((LineSeries)mcSDChart.Series[1]).ItemsSource = lstObjWeight;
             ((LineSeries)mcSDChart.Series[2]).ItemsSource = lstObjHC;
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

        private void datagrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
