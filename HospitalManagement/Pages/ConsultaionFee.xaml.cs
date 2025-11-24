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
using System.Collections.ObjectModel;

using System.Reflection;

namespace HospitalManagement.Pages
{
    public class PatientPaymentInfo
    {
        public int SerialNo { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime ConsultationDate { get; set; }
        public int CaseId { get; set; }
        public int PaidAmount { get; set; }
        public int BalanceAmount { get; set; }
        public int TotalAmount { get; set; }
        public string Status { get; set; }
        public int PaymentId { get; set; }
        public string PrescriptionIssued { get; set; }
    }

    public class PatientMedicineInfo
    {
        public bool chkItem { get; set; }
        public string MedicineName { get; set; }
        public int Unit { get; set; }
        public int Rate { get; set; }
        public int Amount { get; set; }
        public bool bBoughtStatus { get; set; }
        public bool bConcessionStatus { get; set; }
    }
    public partial class ConsultaionFee : Page
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        string m_strName = string.Empty;
        List<Medicine> m_lstSelectedMed = new List<Medicine>();
        List<Medicine> m_lstSelectedMedOld = new List<Medicine>();
        List<MiscellaneousItem> m_lstSelectedMisc = new List<MiscellaneousItem>();
        List<PatientMedicineInfo> m_lstSelectedPatientMedicalInfo = new List<PatientMedicineInfo>();
        DateTime selectedDate = DateTime.Today.Date;
        int nSelectedCaseId = 0;
        int nMainGridCurrSelectedIndex = -1;
        public ConsultaionFee(int nRegNo, string strName)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
            m_strName = strName;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            SetDataGrid();
            btnSave.IsEnabled = false;
        }

        private void SetDataGrid()
        {
            DataTable dt = myDB.GetPaymentInfoForPatient(m_nRegNo);
            List<Medicine> medList = new List<Medicine>();
            
            var list = new PatientPaymentInfo[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DateTime ConsultationDate = DateTime.Now.Date;
                if (DBNull.Value.Equals(dt.Rows[i]["ConsultDate"]))
                    ConsultationDate = DateTime.MinValue;
                else
                    ConsultationDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString());

                var item = new PatientPaymentInfo
                {
                    SerialNo = i + 1,
                    PaymentDate = Convert.ToDateTime(dt.Rows[i]["PaidDate"].ToString()),
                    ConsultationDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()),
                    CaseId = int.Parse(dt.Rows[i]["CaseId"].ToString()),
                    PaidAmount = int.Parse(dt.Rows[i]["PaidAmount"].ToString()),
                    BalanceAmount= int.Parse(dt.Rows[i]["BalanceAmount"].ToString()),
                    TotalAmount= int.Parse(dt.Rows[i]["TotalAmount"].ToString()),
                    Status = dt.Rows[i]["PaidStatus"].ToString(),
                    PaymentId= int.Parse(dt.Rows[i]["Id"].ToString())             
                };
                list[i] = item;
            }
            this.DataContext = list;
            grd.SelectedIndex = nMainGridCurrSelectedIndex;
        }

        private int GetTotalValue(List<Medicine> lstMed, List<MiscellaneousItem> lstMisc)
        {
            int ntotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession != true)
                    ntotal = ntotal + lstMed[i].Rate;
            }
            for (int i = 0; i < lstMisc.Count; i++)
            {
                if (lstMisc[i].bConcession != true)
                    ntotal = ntotal + lstMisc[i].Rate;
            }
            return ntotal;
        }

        private void GetFeesDetails(int PaymentId)
        {
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, PaymentId);
            m_lstSelectedMed = new List<Medicine>();
            m_lstSelectedMedOld = new List<Medicine>();
            m_lstSelectedMisc = new List<MiscellaneousItem>();
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
                lblTotal.Content = "";
            }
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    m_lstSelectedMed = myDB.DeserializeList<Medicine>(val);
                    m_lstSelectedMedOld= myDB.DeserializeList<Medicine>(val);
                }

            }
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Miscellaneous"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Miscellaneous"];
                    m_lstSelectedMisc = myDB.DeserializeList<MiscellaneousItem>(val);
                }

            }
            LoadDataGrid(m_lstSelectedMed, m_lstSelectedMisc);
        }

        private void LoadDataGrid(List<Medicine> lstMedicine, List<MiscellaneousItem> lstMiscItem)
        {
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
                lblTotal.Content = "";
                lstMedicine.Clear();
                lstMiscItem.Clear();
            }
            ObservableCollection<PatientMedicineInfoForPayment> collectionMedicine = new ObservableCollection<PatientMedicineInfoForPayment>();
            int nTotal = 0;
            for (int i = 0; i < lstMedicine.Count; i++)
            {
                collectionMedicine.Add(new PatientMedicineInfoForPayment()
                {
                    chkItem = !lstMedicine[i].bConcession,
                    MedicineName = lstMedicine[i].MedicineName,
                    Unit = lstMedicine[i].Quantity,
                    Amount= lstMedicine[i].Rate,
                    Rate= lstMedicine[i].Rate/ lstMedicine[i].Quantity,
                    bBoughtStatus= lstMedicine[i].bBuyStatus,
                    bBill= lstMedicine[i].bBill,
                    bRejectByPatient = lstMedicine[i].bRejectByPatient,
                    bConcessionStatus = lstMedicine[i].bConcession,
                    bMiscItems = false,
                    bAddedByNurse= lstMedicine[i].bAddedByNurse
                });
               // nTotal = nTotal + lstMedicine[i].Rate;
            }
            for (int i = 0; i < lstMiscItem.Count; i++)
            {
                collectionMedicine.Add(new PatientMedicineInfoForPayment()
                {
                    chkItem = true,
                    MedicineName = lstMiscItem[i].ItemName,
                    Unit = 1,
                    Amount = lstMiscItem[i].Rate,
                    Rate = lstMiscItem[i].Rate,
                    bBoughtStatus = lstMiscItem[i].bBuyStatus,
                    bBill= lstMiscItem[i].bBill,
                    bRejectByPatient=false,
                    bConcessionStatus = lstMiscItem[i].bConcession,
                    bMiscItems = true,
                    bAddedByNurse = false
                });
                //nTotal = nTotal + lstMiscItem[i].Rate;
            }
            dataGridMed.ItemsSource = collectionMedicine;
            dataGridMed.Items.Refresh();
            lblTotal.Content = GetTotalValue(lstMedicine, lstMiscItem).ToString();
        }

        private void grd_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(grd.SelectedIndex >-1)
            {
                PatientPaymentInfo obj = grd.SelectedItem as PatientPaymentInfo;
                if (obj.Status == "Paid")
                {
                    btnSave.IsEnabled = false;
                    dataGridMed.IsEnabled = false;
                }         
                else
                {
                    btnSave.IsEnabled = true;
                    dataGridMed.IsEnabled = true;
                }
                    
                GetFeesDetails(obj.PaymentId);
                selectedDate = obj.ConsultationDate.Date;
                nSelectedCaseId = obj.CaseId;
               // lblTotal.Content = obj.TotalAmount.ToString();
                nMainGridCurrSelectedIndex = grd.SelectedIndex;
            }
            
        }

        private void intupNumeric_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (Xceed.Wpf.Toolkit.IntegerUpDown)sender;
                m_lstSelectedMed[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                m_lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstSelectedMed[currentRowIndex].MedicineName);
                LoadDataGrid(m_lstSelectedMed,m_lstSelectedMisc);
            }
        }
        private int CalcualteRate(int nQuantity, string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
        }

        private byte[] GetCaseHistoryMedicineData()
        {
            byte[] byteVal = null;
            List<Medicine> lstCaseHistoryMedicine = new List<Medicine>();
            DataTable dt = myDB.GetCaseHistoryFromCaseId(m_nRegNo, nSelectedCaseId);
            if (dt.Rows[0]["Medicine"] != DBNull.Value)
            {
                byte[] val = (byte[])dt.Rows[0]["Medicine"];
                lstCaseHistoryMedicine = myDB.DeserializeList<Medicine>(val);
            }
            if (m_lstSelectedMed.Count == lstCaseHistoryMedicine.Count)
            {
                byteVal = myDB.SerializeList<Medicine>(m_lstSelectedMed);
            }
            else//Paid but newly added
            {
                for (int i = 0; i < lstCaseHistoryMedicine.Count; i++)
                {
                    for (int j = 0; j < m_lstSelectedMed.Count; j++)
                    {
                        if (lstCaseHistoryMedicine[i].SlNo == m_lstSelectedMed[j].SlNo)
                        {
                            lstCaseHistoryMedicine[i].bBuyStatus = m_lstSelectedMed[j].bBuyStatus;
                            lstCaseHistoryMedicine[i].bConcession = m_lstSelectedMed[j].bConcession;
                            lstCaseHistoryMedicine[i].bBill = m_lstSelectedMed[j].bBill;
                            lstCaseHistoryMedicine[i].bRejectByPatient = m_lstSelectedMed[j].bRejectByPatient;
                            lstCaseHistoryMedicine[i].bAddedByNurse = m_lstSelectedMed[j].bAddedByNurse;
                        }
                    }
                }
                byteVal = myDB.SerializeList<Medicine>(lstCaseHistoryMedicine);
            }
            return byteVal;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            PatientPaymentInfo obj = grd.SelectedItem as PatientPaymentInfo;
            if (CheckMedicineModifiedOutside(obj.PaymentId))
            {
                MessageBox.Show("Selected Payment has been modified.Kindly press refresh button before the payment.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show("Do you want to Save the changes?", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
                byte[] data = myDB.SerializeList<Medicine>(m_lstSelectedMed);      
                int nNewTotal = 0;
                int nBalanceAmount = 0;
               
                string strPaidStatus = myDB.GetPaidStatus(obj.PaymentId,m_nRegNo);
                nNewTotal = int.Parse(lblTotal.Content.ToString());
                byte[] dataCaseHistory = GetCaseHistoryMedicineData();
                if (strPaidStatus == "NP")
                {
                    if (nNewTotal == 0)
                        strPaidStatus = "Paid";
                   
                    if (myDB.UpdatePaymentForCaseHistory1(m_nRegNo, obj.PaymentId, data, nNewTotal, strPaidStatus))
                    {
                        if(myDB.UpdateMedicineToCaseHistory(m_nRegNo,nSelectedCaseId,dataCaseHistory))
                        {
                            MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            SetDataGrid();
                        }
                        
                    }

                    else
                        MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    nBalanceAmount = nNewTotal - obj.PaidAmount;
                    if (nBalanceAmount == 0)
                        strPaidStatus = "Paid";
                    if (myDB.UpdateMedicineToCaseHistoryAndPayment(m_nRegNo, nSelectedCaseId, dataCaseHistory, data, nNewTotal, nBalanceAmount, strPaidStatus, obj.PaymentId))
                    {
                        MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        SetDataGrid();
                    }

                    else
                        MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
               
                
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private void chkMedicine_Checked(object sender, RoutedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                //m_lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstSelectedMed[currentRowIndex].MedicineName);
                int nPrevTotal = Convert.ToInt32(lblTotal.Content.ToString());
                lblTotal.Content = nPrevTotal + m_lstSelectedMed[currentRowIndex].Rate;
                m_lstSelectedMed[currentRowIndex].bConcession = false;
            }
        }

        private void chkMedicine_Unchecked(object sender, RoutedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                //m_lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstSelectedMed[currentRowIndex].MedicineName);
                int nPrevTotal = Convert.ToInt32(lblTotal.Content.ToString());
                lblTotal.Content = nPrevTotal-m_lstSelectedMed[currentRowIndex].Rate;
                m_lstSelectedMed[currentRowIndex].bConcession = true;
            }
        }

        private void intupNumeric_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void intupNumeric_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

        }

        private void Refresh()
        {
            lblTotal.Content = "";
            btnSave.IsEnabled = false;

            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }
            if (m_lstSelectedMed.Count > 0)
                m_lstSelectedMed.Clear();
            if (m_lstSelectedMedOld.Count > 0)
                m_lstSelectedMedOld.Clear();

            if (m_lstSelectedMisc.Count > 0)
                m_lstSelectedMisc.Clear();

                SetDataGrid();

            nSelectedCaseId = 0;
        }

        private bool CheckMedicineModifiedOutside(int PaymentId)
        {
            bool bRet = false;
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, PaymentId);

            List<Medicine> lstCurrMed = new List<Medicine>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    lstCurrMed = myDB.DeserializeList<Medicine>(val);
                }

            }
            if (lstCurrMed != null)
            {
                bool isEqual = m_lstSelectedMedOld.SequenceEqual(lstCurrMed, new ListComparerProperty());
                if (isEqual)
                    bRet = false;
                else
                    bRet = true;
            }
            return bRet;
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }  
}

