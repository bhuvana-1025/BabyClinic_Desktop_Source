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
using System.Text.RegularExpressions;
using System.Data;
using System.Net;
using System.Collections.ObjectModel;

namespace HospitalManagement.Pages
{
    public class MedicineBuyAlonePageGridView
    {
        public int SlNo { get; set; }
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public int Rate { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Notes { get; set; }
        public bool bBuyStatus { get; set; }
        public bool bConcession { get; set; }
        public bool bBill { get; set; }
        public bool chkItem { get; set; }
    }
    public partial class BuyMedicineAlonePage : Page
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        bool bInit = false;
        List<string> lstDrugs = new List<string>();
        List<Medicine> m_lstMed = new List<Medicine>();
        List<MedicineBuyAlonePageGridView> m_lstMedGridView = new List<MedicineBuyAlonePageGridView>();
        public BuyMedicineAlonePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            bInit = true;
            LoadDrugs();
            bInit = false;
            btnSave.IsEnabled = false;
        }

        public void UpdatePatentInfo(int nRegNo)
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(nRegNo);
            txtMobileNo.Content = objPatient.m_mobileNo;
            txtPlace.Content = objPatient.m_Place;
            txtFatherName.Content = objPatient.m_FatherName;
            txtMotherName.Content = objPatient.m_MotherName;
            txtName.Content = objPatient.m_PatientName;
        }

        private void LoadDrugs()
        {
            DataTable dtDrugs = myDB.GetDrugsList();
            for (int i = 0; i < dtDrugs.Rows.Count; i++)
            {
                lstDrugs.Add(dtDrugs.Rows[i]["DrugName"].ToString());
            }
            this.autoSuggestionListconrol.AutoSuggestionList = lstDrugs;
        }

        private void SaveHistory(int nPaymentId)
        {
            CaseHistory objCase = new CaseHistory();
            objCase.RegNo = m_nRegNo;
            objCase.MainComplaint = "Medicine";
            objCase.SubComplaint = "Medicine";
            objCase.Height = 0;
            objCase.Weight = 0;
            objCase.DateOfConsulting = DateTime.Now.ToString();
            objCase.HC = 0;
            objCase.PaymentId = nPaymentId.ToString();
            byte[] data = myDB.SerializeList<Medicine>(m_lstMed);
            objCase.Medicine = data;
            if (myDB.AddCaseHistory(objCase))
            {
                if(myDB.UpdateCaseIdToPayment(nPaymentId,myDB.GetCaseIdFromPaymentId(m_nRegNo, nPaymentId.ToString())))
                {

                }
            }
            List<Medicine> myList2 = myDB.DeserializeList<Medicine>(objCase.Medicine);
        }

        private void txtRegNo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtRegNo.Text == "")
                return;

            m_nRegNo = int.Parse(txtRegNo.Text.ToString());
            UpdatePatentInfo(m_nRegNo);
           
        }
        private int CalcualteRate(int nQuantity, string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
        }

        private void LoadDataGrid()
        {
            bInit = true;
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }
            this.dataGridMed.ItemsSource = m_lstMedGridView;
            dataGridMed.Items.Refresh();
            bInit = false;
        }
        private void btnAddMedicine_Click(object sender, RoutedEventArgs e)
        {
           
            Medicine bObj = new Medicine();
            bObj.SlNo = m_lstMed.Count + 1;
            bObj.MedicineName = autoSuggestionListconrol.autoTextBox.Text.ToString();
            if (bObj.MedicineName == "")
                return;
            if (!myDB.CheckAlreadDrugItemExist(bObj.MedicineName))
            {
                MessageBox.Show("Invalid Drugs Name.Contact admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            bObj.Quantity = 1;
            bObj.Rate = CalcualteRate(1, bObj.MedicineName);
            bObj.bBuyStatus = false;
            bObj.bConcession = false;
            bObj.bBill = false;
            bObj.Frequency = "";
            bObj.Duration = "";
            bObj.Notes = "";
            m_lstMed.Add(bObj);

            MedicineBuyAlonePageGridView bObjGridView = new MedicineBuyAlonePageGridView();
            bObjGridView.SlNo = bObj.SlNo;
            bObjGridView.MedicineName = bObj.MedicineName;
            bObjGridView.Quantity = bObj.Quantity;
            bObjGridView.Rate = bObj.Rate;
            bObjGridView.bBuyStatus = bObj.bBuyStatus;
            bObjGridView.bBill = bObj.bBill;
            bObjGridView.bConcession = bObj.bConcession;
            bObjGridView.Frequency = bObj.Frequency;
            bObjGridView.Duration = bObj.Duration;
            bObjGridView.Notes = bObj.Notes;
            bObjGridView.chkItem = true;
            m_lstMedGridView.Add(bObjGridView);
            LoadDataGrid();
            GetPayableAmount();
        }

        private void txtRegNo_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }


        private void txtPaidAmount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtPaidAmount.Text == "0")
            {
                if (txtBalanceAmount != null)
                {
                    txtBalanceAmount.Text = "0";
                    btnSave.IsEnabled = false;
                    return;
                }
                else
                {
                    return;
                }

            }
            else
                btnSave.IsEnabled = true;
            if (txtPaidAmount.Text != "")
            {
                int nPaidAmount = int.Parse(txtPaidAmount.Text.ToString());
                int nPayableAmount = int.Parse(txtPayableAmount.Text.ToString());
                if (nPaidAmount == nPayableAmount)
                    txtBalanceAmount.Text = "0";
                else
                    txtBalanceAmount.Text = (nPayableAmount - nPaidAmount).ToString();
            }
        }

        private void  GetPayableAmount()
        {
            int nPayableAmount = 0;
            for(int i=0;i<m_lstMed.Count;i++)
            {
                if(m_lstMed[i].bConcession == false)
                   nPayableAmount = nPayableAmount + m_lstMed[i].Rate;
            }
            txtPayableAmount.Text = nPayableAmount.ToString();
            return ;
        }
        private void intupNumeric_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (!bInit)
            {
                int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
                if (currentRowIndex >= 0)
                {
                    var selectedVal = (Xceed.Wpf.Toolkit.IntegerUpDown)sender;
                    m_lstMed[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                    m_lstMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstMed[currentRowIndex].MedicineName);

                    m_lstMedGridView[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                    m_lstMedGridView[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstMedGridView[currentRowIndex].MedicineName);
                    GetPayableAmount();
                }
            }
        }

        private void txtFrequency_TextChanged(object sender, TextChangedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (TextBox)sender;
                m_lstMed[currentRowIndex].Frequency = selectedVal.Text;
                m_lstMedGridView[currentRowIndex].Frequency = selectedVal.Text;
            }
        }

        private void RefreshMedicineGrid()
        {
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
               
            }
            txtPaidAmount.Text = "";
            txtPayableAmount.Text = "";
            txtBalanceAmount.Text = "";
            if (m_lstMed.Count > 0)
                m_lstMed.Clear();
            if (m_lstMedGridView.Count > 0)
                m_lstMedGridView.Clear();
            btnSave.IsEnabled = false;
          
        }

        private void RefreshBalancePaidGrid()
        {
           
            txtPaidAmount.Text = "";
            txtPayableAmount.Text = "";
            txtBalanceAmount.Text = "";

         
            if (m_lstMed.Count > 0)
                m_lstMed.Clear();
            if (m_lstMedGridView.Count > 0)
                m_lstMedGridView.Clear();
            btnSave.IsEnabled = false;
          
        }

        private void txtDuration_TextChanged(object sender, TextChangedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (TextBox)sender;
                m_lstMed[currentRowIndex].Duration = selectedVal.Text;
                m_lstMedGridView[currentRowIndex].Duration = selectedVal.Text;
            }
        }

        private void txtNotes_TextChanged(object sender, TextChangedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (TextBox)sender;
                m_lstMed[currentRowIndex].Notes = selectedVal.Text;
                m_lstMedGridView[currentRowIndex].Notes = selectedVal.Text;
            }
        }

        private void btnMedClose_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = dataGridMed.SelectedItem;
            int index = dataGridMed.SelectedIndex;
            if (selectedItem != null)
            {
                m_lstMed.RemoveAt(index);
                m_lstMedGridView.RemoveAt(index);
                for (int i = 0; i < m_lstMed.Count; i++)
                {
                    Medicine b = m_lstMed[i];
                    b.SlNo = i + 1;
                    MedicineBuyAlonePageGridView v = m_lstMedGridView[i];
                    v.SlNo = i + 1;
                }
                LoadDataGrid();
                GetPayableAmount();
            }
        }

        private void autoSuggestionListconrol_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }

       
    

        private void chkMedicine_Checked(object sender, RoutedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                //m_lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstSelectedMed[currentRowIndex].MedicineName);
               
                m_lstMedGridView[currentRowIndex].chkItem = true;
                m_lstMed[currentRowIndex].bConcession = false;
                m_lstMedGridView[currentRowIndex].bConcession = false;
                GetPayableAmount();
            }
        }

        private void chkMedicine_Unchecked(object sender, RoutedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                m_lstMedGridView[currentRowIndex].chkItem = false;
                m_lstMed[currentRowIndex].bConcession = true;
                m_lstMedGridView[currentRowIndex].bConcession = true;
                GetPayableAmount();
            }
        }

        private string GetBillNo(int nPaymentId, string PaidStatus)
        {
            string strBillNo = "";
            if (PaidStatus == "PWB")
            {
                strBillNo = "NCHB" + nPaymentId.ToString("D7");
                while (myDB.CheckAlreadyInBillNo(strBillNo) == true)
                {
                    int nOccuance = strBillNo.ToCharArray().Count(c => c == 'B');
                    string strTempB = new String('B', nOccuance + 1);
                    strBillNo = "NCH" + strTempB + nPaymentId.ToString("D7");
                }
            }

            else
                strBillNo = "NCH" + nPaymentId.ToString("D7");
            return strBillNo;
        }
        private void GetBill(int nRegNo, int nPaymentId, string strBillNo, int nCurrPaidAmount)
        {
            if (MessageBox.Show("Bill Generated.Do you want to print/view the Bill?", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
                BillReportWindow rpt = new BillReportWindow(nRegNo, nPaymentId, strBillNo, nCurrPaidAmount);
                rpt.ShowDialog();
            }
        }
        private void Refresh()
        {
            RefreshBalancePaidGrid();
            RefreshMedicineGrid();
            txtRegNo.Text = "";
            txtName.Content = "";
            txtFatherName.Content = "";
            txtMotherName.Content = "";
            txtMobileNo.Content = "";
            txtPlace.Content = "";
        }

        private int GetTotalAmount(List<Medicine> lstMed)
        {
            int nTotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession == false)
                {
                    if (lstMed[i].bBuyStatus == true)
                    {
                        nTotal = nTotal + lstMed[i].Rate;
                    }
                }
            }
            return nTotal;
        }
        private List<Medicine> GetCaseHistoryMedicineData()
        {
           
            List<Medicine> lstCaseHistoryMedicine = new List<Medicine>();
            //DataTable dt = myDB.GetCaseHistoryFromConsultDate(m_nRegNo, DateTime.Now.Date);
            //if (dt.Rows[0]["Medicine"] != DBNull.Value)
            //{
            //    byte[] val = (byte[])dt.Rows[0]["Medicine"];
            //    lstCaseHistoryMedicine = myDB.DeserializeList<Medicine>(val);
            //}
           
            //for(int i=0;i< lstCaseHistoryMedicine.Count;i++)
            //{
            //    lstCaseHistoryMedicine[i].bBuyStatus = true;
            //}
            
            return lstCaseHistoryMedicine;
        }

        private List<MiscellaneousItem> UpdateBuystatusForMiscItem(byte[] byteMiscData)
        {          
            List<MiscellaneousItem> lstMiscItem = new List<MiscellaneousItem>();
            //DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo,m_lstSelectedOldPayment.PaymentId);
            if (byteMiscData != null)
            {
                byte[] val = byteMiscData;
                lstMiscItem = myDB.DeserializeList<MiscellaneousItem>(val);
            }

            for (int i = 0; i < lstMiscItem.Count; i++)
            {
                lstMiscItem[i].bBuyStatus = true;
            }
            return lstMiscItem;
        }
      


        private Payment GetOldPaymentInfo(int nPaymentID)
        {
            Payment obj = new Payment();
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, nPaymentID);
            if(dt.Rows.Count >0)
            {
                for(int i=0;i< dt.Rows.Count;i++)
                {
                    obj.nPaymentId = int.Parse(dt.Rows[i]["Id"].ToString());
                    obj.RegNo= int.Parse(dt.Rows[i]["RegNo"].ToString());
                    obj.PatientName = dt.Rows[i]["Name"].ToString();
                    obj.PaidDate = Convert.ToDateTime(dt.Rows[i]["PaidDate"].ToString());
                    if (dt.Rows[i]["Medicine"] != DBNull.Value)
                        obj.Medicine = (byte[])dt.Rows[i]["Medicine"];
                    else
                        obj.Medicine = null;
                    obj.ConsultDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString());
                    obj.Status = dt.Rows[i]["PaidStatus"].ToString();
                    obj.BalanceAmount = int.Parse(dt.Rows[i]["BalanceAmount"].ToString());
                    obj.PaidAmount = int.Parse(dt.Rows[i]["PaidAmount"].ToString());
                    obj.TotalAmount = int.Parse(dt.Rows[i]["TotalAmount"].ToString());
                    if (dt.Rows[i]["Miscellaneous"] != DBNull.Value)
                        obj.Miscellaneous = (byte[])dt.Rows[i]["Miscellaneous"];
                    else
                        obj.Miscellaneous = null;
                    obj.BalancePaid= int.Parse(dt.Rows[i]["BalancePaid"].ToString());
                }
            }
            return obj;
        }


        private void PaymentForOpenFilePatient()
        {
            //Payment oldPayment = GetOldPaymentInfo(myDB.GetPaymentIdFromConsultDate(m_nRegNo,DateTime.Now.Date));
            //Payment newPayment = new Payment();

            
            //newPayment.RegNo = oldPayment.RegNo;
            //newPayment.PatientName = oldPayment.PatientName;
            //newPayment.PaidDate = DateTime.Now.Date;
            //newPayment.ConsultDate = oldPayment.ConsultDate;

            //if (oldPayment.Status == "NP")//Not paid
            //{
            //    newPayment.nPaymentId = oldPayment.nPaymentId;

            //}
            //else if(oldPayment.Status == "PWB")//Paid with Balance
            //{
            //    newPayment.nPaymentId = oldPayment.nPaymentId;
            //    newPayment.Miscellaneous = oldPayment.Miscellaneous;
            //}
            //else//Paid
            //{
            //    newPayment.nPaymentId = myDB.GetMaxPaymentId()+1;
            //    newPayment.Miscellaneous = oldPayment.Miscellaneous;
            //}

           
        }

        private void UpdatePaymentForNewMedicine()
        {
            if (myDB.CheckAlreadyPatientOpenFile(m_nRegNo))
            {

            }
            else//Not open
            {

            }
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtRegNo.Text == "" || txtRegNo.Text== null)
            {
                MessageBox.Show("Enter the patient MR No.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (int.Parse(txtBalanceAmount.Text) < 0)
            {
                MessageBox.Show("Paid amount should not be grater than payable amount.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            
        }

        private void btnPrescription_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
