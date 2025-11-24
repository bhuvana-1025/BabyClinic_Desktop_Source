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
    public class PatientMedicineInfoForPayment
    {
        public bool chkItem { get; set; }
        public string MedicineName { get; set; }
        public int Unit { get; set; }
        public int Rate { get; set; }
        public int Amount { get; set; }
        public bool bBoughtStatus { get; set; }
        public bool bBill { get; set; }
        public bool bRejectByPatient { get; set; }
        public bool bPrescription { get; set; }
        public bool bConcessionStatus { get; set; }
        public bool bMiscItems { get; set; }
        public bool bAddedByNurse { get; set; }
    }

    public partial class PaymentGateway : Page
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        List<Medicine> m_lstSelectedMed = new List<Medicine>();
        List<Medicine> m_lstSelectedMedOld = new List<Medicine>();
        List<PatientMedicineInfoForPayment> m_lstSelectedPatientMedicalInfo = new List<PatientMedicineInfoForPayment>();
        List<int> m_lstUncheckedIndex = new List<int>();
        DateTime selectedDate = DateTime.Today.Date;
        DateTime PrevPaidDate = DateTime.Today.Date;
        int nSelectedCaseId = 0;
        int nSelectedPaymentId = 0;
        int nSelectedPayableAmount = 0;
        string strSelectedPrescriptionIssued = "false";
        bool bBalancePaid = false;
        List<MiscellaneousItem> m_lstSelectedMisc = new List<MiscellaneousItem>();
       
        public PaymentGateway(int nRegNo)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            btnSave.IsEnabled = false;
            SetDataGrid(m_nRegNo);
            UpdatePatentInfo(m_nRegNo);
        }


        private void Refresh()
        {
            txtBalanceAmount.Text = "0";
            txtPaidAmount.Text = "0";
            txtPayableAmount.Text = "0";
            txtMiscRs.Text = "";
            txtMiscellaneous.Text = "";
            
            btnSave.IsEnabled = false;
        
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }
            if(m_lstSelectedMed.Count >0)
               m_lstSelectedMed.Clear();

            if (m_lstSelectedMisc.Count > 0)
                m_lstSelectedMisc.Clear();

            if (m_lstSelectedMedOld.Count > 0)
                m_lstSelectedMedOld.Clear();


            if (GlobalVariables.m_lstGlobalMedicine.Count > 0)
                GlobalVariables.m_lstGlobalMedicine.Clear();

            if (m_nRegNo >0)
              SetDataGrid(m_nRegNo);

            nSelectedPaymentId = 0;
            strSelectedPrescriptionIssued = "false";
        }
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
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
        private void SetDataGrid(int nRegNo)
        {
            DataTable dt = myDB.GetPaymentInfoForNotPaidPatient(nRegNo);
            List<Medicine> medList = new List<Medicine>();

            var list = new PatientPaymentInfo[dt.Rows.Count];
            ObservableCollection<PatientPaymentInfo> collectionPateintPaymentInfo = new ObservableCollection<PatientPaymentInfo>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["CaseId"] == DBNull.Value)
                    continue;
                DateTime ConsultationDate = DateTime.Now.Date;
                if (DBNull.Value.Equals(dt.Rows[i]["ConsultDate"]))
                    ConsultationDate = DateTime.MinValue;
                else
                    ConsultationDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString());

                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    medList = myDB.DeserializeList<Medicine>(val);
                }

                // var item = new PatientPaymentInfo
                collectionPateintPaymentInfo.Add(new PatientPaymentInfo()
                {
                    SerialNo = i + 1,
                    PaymentDate = Convert.ToDateTime(dt.Rows[i]["PaidDate"].ToString()),
                    ConsultationDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()),
                    PaidAmount = int.Parse(dt.Rows[i]["PaidAmount"].ToString()),
                    BalanceAmount = int.Parse(dt.Rows[i]["BalanceAmount"].ToString()),
                    TotalAmount= int.Parse(dt.Rows[i]["TotalAmount"].ToString()),
                    Status = dt.Rows[i]["PaidStatus"].ToString(),
                    PaymentId= int.Parse(dt.Rows[i]["Id"].ToString()),
                    CaseId= int.Parse(dt.Rows[i]["CaseId"].ToString()),
                    PrescriptionIssued= dt.Rows[i]["PrescriptionIssued"].ToString(),
                });
              //  list[i] = item;
            }
            // this.DataContext = list;
            grd.ItemsSource = collectionPateintPaymentInfo;
            grd.Items.Refresh();
            grd.SelectedIndex = -1;
        }
        private void txtMedicine_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void txtConsult_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void grd_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grd.SelectedIndex > -1)
            {
                PatientPaymentInfo obj = grd.SelectedItem as PatientPaymentInfo;
                GetFeesDetails(obj.PaymentId);
                selectedDate = obj.ConsultationDate.Date;
                nSelectedCaseId = obj.CaseId;
                PrevPaidDate = obj.PaymentDate.Date;
                nSelectedPaymentId = obj.PaymentId;
                nSelectedPayableAmount = obj.TotalAmount;
                strSelectedPrescriptionIssued = obj.PrescriptionIssued;
                btnSave.IsEnabled = false;
                txtPayableAmount.Text = obj.TotalAmount.ToString();
                if(obj.BalanceAmount != 0)
                {
                    txtPayableAmount.Text = obj.BalanceAmount.ToString();
                    bBalancePaid = true;
                    txtMiscellaneous.IsEnabled = false;
                    txtMiscRs.IsEnabled = false;
                    btnAdd.IsEnabled = false;
                    btnRemove.IsEnabled = false;
                    btnAddMedicine.IsEnabled = false;
                }
                else
                {
                    bBalancePaid = false;
                    txtMiscellaneous.IsEnabled = true;
                    txtMiscRs.IsEnabled = true;
                    btnAdd.IsEnabled = true;
                    btnRemove.IsEnabled = true;
                    btnAddMedicine.IsEnabled = true;
                }
            }
        }

     
        private int CalcualteRate(int nQuantity, string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
        }

        private void LoadDataGrid(List<Medicine> lstMedicine,List<MiscellaneousItem> lstMiscItem)
        {
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
                txtBalanceAmount.Text = "0";
                txtPaidAmount.Text = "0";
                txtPayableAmount.Text = "0";
                txtMiscellaneous.Text = "";
                txtMiscRs.Text = "";
            }
            ObservableCollection<PatientMedicineInfoForPayment> collectionMedicine = new ObservableCollection<PatientMedicineInfoForPayment>();
            for (int i = 0; i < lstMedicine.Count; i++)
            {
                bool bCheckItem = true;
                if(lstMedicine[i].bConcession == true)
                {
                    bCheckItem = false;
                }
                else if(lstMedicine[i].bRejectByPatient == true)
                {
                    bCheckItem = false;
                }
                collectionMedicine.Add(new PatientMedicineInfoForPayment()
                {
                    chkItem = bCheckItem,
                    MedicineName = lstMedicine[i].MedicineName,
                    Unit = lstMedicine[i].Quantity,
                    Amount = lstMedicine[i].Rate,
                    Rate = lstMedicine[i].Rate / lstMedicine[i].Quantity,
                    bBoughtStatus = lstMedicine[i].bBuyStatus,
                    bBill= lstMedicine[i].bBill,
                    bRejectByPatient= lstMedicine[i].bRejectByPatient,
                    bConcessionStatus = lstMedicine[i].bConcession,
                    bMiscItems = false,
                    bPrescription= lstMedicine[i].bPrescription,
                    bAddedByNurse = lstMedicine[i].bAddedByNurse,
                });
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
                    bConcessionStatus = lstMiscItem[i].bConcession,
                    bRejectByPatient=false,
                    bMiscItems=true,
                    bAddedByNurse=false
                    
                });
            }
            dataGridMed.ItemsSource = collectionMedicine;
            dataGridMed.Items.Refresh();
        }

        private void GetFeesDetails(int PaymentId)
        {
            if (m_lstSelectedMed.Count > 0)
                m_lstSelectedMed.Clear();
            if (m_lstSelectedMisc.Count > 0)
                m_lstSelectedMisc.Clear();
            if (m_lstSelectedMedOld.Count > 0)
                m_lstSelectedMedOld.Clear();


            if (GlobalVariables.m_lstGlobalMedicine.Count > 0)
                GlobalVariables.m_lstGlobalMedicine.Clear();
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, PaymentId);
            m_lstSelectedMed = new List<Medicine>();
            m_lstSelectedMedOld = new List<Medicine>();
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
                //lblTotal.Content = "";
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

        private void chkMedicine_Unchecked(object sender, RoutedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                //m_lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstSelectedMed[currentRowIndex].MedicineName);
                int nPrevTotal = Convert.ToInt32(txtPayableAmount.Text.ToString());
                txtPayableAmount.Text = (nPrevTotal - m_lstSelectedMed[currentRowIndex].Rate).ToString();
                m_lstSelectedMed[currentRowIndex].bRejectByPatient = true;
                m_lstUncheckedIndex.Add(currentRowIndex);
                txtBalanceAmount.Text = "0";
                txtPaidAmount.Text = "0";
            }
        }

        private void chkMedicine_Checked(object sender, RoutedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                //m_lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstSelectedMed[currentRowIndex].MedicineName);
                int nPrevTotal = Convert.ToInt32(txtPayableAmount.Text.ToString());
                txtPayableAmount.Text = (nPrevTotal + m_lstSelectedMed[currentRowIndex].Rate).ToString();
                m_lstSelectedMed[currentRowIndex].bRejectByPatient= false;
                if (m_lstUncheckedIndex.Contains(currentRowIndex))
                    m_lstUncheckedIndex.Remove(currentRowIndex);
                txtBalanceAmount.Text = "0";
                txtPaidAmount.Text = "0";
               
            }
        }

        private void txtPaidAmount_TextChanged(object sender, TextChangedEventArgs e)
        {           
            if (txtPaidAmount.Text == "0")
            {
                if(txtBalanceAmount !=null)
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
            if(txtPaidAmount.Text != "")
            {
                int nPaidAmount = int.Parse(txtPaidAmount.Text.ToString());
                int nPayableAmount = int.Parse(txtPayableAmount.Text.ToString());
                if (nPaidAmount == nPayableAmount)
                    txtBalanceAmount.Text = "0";
                else
                    txtBalanceAmount.Text = (nPayableAmount - nPaidAmount).ToString();
            }
            
        }
        private int GetTotalAmount(List<Medicine> lstMed,List<MiscellaneousItem> lstMisc)
        {
            int nTotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession == false )
                {
                    if(lstMed[i].bBuyStatus== true)
                    {
                        nTotal = nTotal + lstMed[i].Rate;
                    }
                }              
            }
            for (int i = 0; i < lstMisc.Count; i++)
            {
               
               nTotal = nTotal + lstMisc[i].Rate;
                  
            }
            return nTotal;
        }

        private string GetBillNo(int nPaymentId, string PaidStatus)
        {
            string strBillNo = "";
            if (PaidStatus == "PWB")
            {
                strBillNo = "CHB" + nPaymentId.ToString("D7");
                while(myDB.CheckAlreadyInBillNo(strBillNo) == true)
                {
                    int nOccuance = strBillNo.ToCharArray().Count(c => c == 'B');
                    string strTempB = new String('B', nOccuance+1);
                    strBillNo="CH"+ strTempB+ nPaymentId.ToString("D7");
                }
            }
                
            else
                strBillNo = "CH" + nPaymentId.ToString("D7");
            return strBillNo;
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
            if(m_lstSelectedMed.Count == lstCaseHistoryMedicine.Count)
            {
                byteVal= myDB.SerializeList<Medicine>(m_lstSelectedMed);
            }
            else//Paid but newly added
            {
                for(int i=0;i< lstCaseHistoryMedicine.Count;i++)
                {
                    for(int j=0;j< m_lstSelectedMed.Count;j++)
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

        private void UpdateBillPaidMedicineStatus(int nPaymentId)
        {
            byte[] byteMisc = null;
            byte[] byteMed = null;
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
        private bool SaveHistory(int nPaymentId,byte[] MedicineData)
        {
            CaseHistory objCase = new CaseHistory();
            objCase.RegNo = m_nRegNo;
            objCase.MainComplaint = "Medicine";
            objCase.SubComplaint = "Medicine Alone";
            objCase.Height = 0;
            objCase.Weight = 0;
            objCase.DateOfConsulting = DateTime.Now.ToString();
            objCase.HC = 0;
            objCase.PaymentId = nPaymentId.ToString();
            objCase.Medicine = MedicineData;
            if (myDB.AddCaseHistory(objCase))
            {
                if (myDB.UpdateCaseIdToPayment(nPaymentId, myDB.GetCaseIdFromPaymentId(m_nRegNo, nPaymentId.ToString())))
                {
                    return true;
                }

            }
            //List<Medicine> myList2 = myDB.DeserializeList<Medicine>(objCase.Medicine);
            return false;
        }
        private void SaveNewMedicineAlone()
        {
            for (int i = 0; i < m_lstSelectedMed.Count; i++)
            {
                if (m_lstSelectedMed[i].bConcession == false)
                {
                    if (m_lstSelectedMed[i].bBuyStatus == false)
                    {
                        if (!m_lstUncheckedIndex.Contains(i))
                        {
                            m_lstSelectedMed[i].bBuyStatus = !m_lstSelectedMed[i].bBuyStatus;
                        }
                    }
                }
            }
            Payment pay = new Payment();
            pay.RegNo = m_nRegNo;
            pay.PatientName = txtName.Content.ToString();
            byte[] dataMisc = myDB.SerializeList<MiscellaneousItem>(m_lstSelectedMisc);
            if (m_lstSelectedMisc.Count == 0)
                pay.Miscellaneous = null;
            else
                pay.Miscellaneous = dataMisc;
            pay.BalanceAmount = int.Parse(txtBalanceAmount.Text.ToString());
            pay.TotalAmount = GetTotalAmount(m_lstSelectedMed, m_lstSelectedMisc);

            if (pay.BalanceAmount == 0)
            {
                pay.Status = "Paid";
                pay.PaidAmount = pay.TotalAmount;
            }
            else
            {
                pay.Status = "PWB";
                pay.PaidAmount = pay.TotalAmount - pay.BalanceAmount;
            }
            
            pay.BalancePaid = 0;
            pay.ConsultDate = DateTime.Today.Date;
            pay.PaidDate = DateTime.Today.Date;
            pay.nPaymentId = myDB.GetMaxPaymentId() + 1;
            pay.CaseId = 0;
            pay.PrescriptionIssued = "false";
            byte[] dataPayment = myDB.SerializeList<Medicine>(m_lstSelectedMed);
            if (m_lstSelectedMed.Count == 0)
                pay.Medicine = null;
            else
                pay.Medicine = dataPayment;

            PaymentCollection objCollection = new PaymentCollection();
            objCollection.RegNo = m_nRegNo;
            objCollection.PatientName = txtName.Content.ToString();
            objCollection.ConsultDate = DateTime.Today.Date;
            objCollection.PaidDate = DateTime.Today.Date;
            objCollection.PaidAmount = int.Parse(txtPaidAmount.Text.ToString());
            if (bBalancePaid)
            {
                objCollection.BalancePaid = int.Parse(txtPaidAmount.Text.ToString());
                objCollection.Balance = int.Parse(txtBalanceAmount.Text.ToString());
                objCollection.Consultation = 0;
                objCollection.Medicine = 0;
            }
            else
            {
                objCollection.BalancePaid = 0;
                objCollection.Balance = int.Parse(txtBalanceAmount.Text.ToString());
                int nConsultation = 0;
                int nMedicine = 0;
                int nMiscItem = 0;
                for (int i = 0; i < m_lstSelectedMed.Count; i++)
                {
                    if (m_lstSelectedMed[i].MedicineName == "Consultation")
                    {
                        if (m_lstSelectedMed[i].bConcession == false && m_lstSelectedMed[i].bBuyStatus == true)
                        {
                            nConsultation = m_lstSelectedMed[i].Rate;
                        }
                    }
                    else
                    {
                        nMedicine = nMedicine + m_lstSelectedMed[i].Rate;
                    }
                }
                for (int i = 0; i < m_lstSelectedMisc.Count; i++)
                {
                    nMiscItem = nMiscItem + m_lstSelectedMisc[i].Rate;
                }

                objCollection.Consultation = nConsultation;
                objCollection.Medicine = nMedicine;
                objCollection.Miscellaneous = nMiscItem;

            }
            objCollection.BillNo = GetBillNo(pay.nPaymentId, pay.Status);
            objCollection.Status = pay.Status;

            BillPrintData objBillPrint = new BillPrintData();
            objBillPrint.RegNo = m_nRegNo;
            objBillPrint.BillNo = objCollection.BillNo;
            objBillPrint.Name = objCollection.PatientName;
            objBillPrint.PaymentId = pay.nPaymentId;
            objBillPrint.PaidAmount = objCollection.PaidAmount;
            objBillPrint.BalanceAmount = objCollection.Balance;
            objBillPrint.PaidDate = objCollection.PaidDate;
            objBillPrint.PaidStatus = pay.Status;

            if (myDB.GetPaidStatus(pay.nPaymentId, m_nRegNo) == "Paid")
            {
                MessageBox.Show("Already Paid. Press Refresh button to get current update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                Refresh();
                return;
            }
            if (myDB.AddPaymentCollection(objCollection))
            {
                if (nSelectedPaymentId == 0)
                {
                    if (myDB.AddPayment(pay))
                    {
                        SaveHistory(pay.nPaymentId, pay.Medicine);
                        if (myDB.AddMiscItem(m_nRegNo, PrevPaidDate, objCollection.PaidDate, pay.Miscellaneous))
                        {
                            MessageBox.Show("Amount Paid successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            myDB.AddBillPrintData(objBillPrint);
                            //GetBill(m_nRegNo, pay.nPaymentId, objCollection.BillNo, int.Parse(txtPaidAmount.Text.ToString()));
                            //if (pay.Status == "Paid")
                            //    UpdateBillPaidMedicineStatus(pay.nPaymentId);
                            Refresh();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                }//PaymentId=0

            }
        }

        private bool CheckMedicineModifiedOutside()
        {
            bool bRet = false;
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, nSelectedPaymentId);
            
            List<Medicine> lstCurrMed = new List<Medicine>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    lstCurrMed = myDB.DeserializeList<Medicine>(val);
                }

            }
            if(lstCurrMed != null)
            {
                bool isEqual = m_lstSelectedMedOld.SequenceEqual(lstCurrMed, new ListComparerProperty());
                if (isEqual)
                    bRet = false;
                else
                    bRet = true;
            }
            return bRet;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtPaidAmount.Text == "")
            {
                MessageBox.Show("Please enter the Paid Amount.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (int.Parse(txtBalanceAmount.Text) < 0)
            {
                MessageBox.Show("Paid amount should not be grater than payable amount.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (nSelectedPaymentId == 0)
            {
                SaveNewMedicineAlone();
                return;
            }      
            if(CheckMedicineModifiedOutside())
            {
                MessageBox.Show("Selected Payment has been modified.Kindly press refresh button before the payment.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            string strPaidStatus = myDB.GetPaidStatus(nSelectedPaymentId, m_nRegNo);
            for(int i=0;i < m_lstSelectedMed.Count;i++)
            {
                if(m_lstSelectedMed[i].bConcession == false)
                {
                    if (m_lstSelectedMed[i].bBuyStatus == false)
                    {
                        if (!m_lstUncheckedIndex.Contains(i))
                        {
                            m_lstSelectedMed[i].bBuyStatus = !m_lstSelectedMed[i].bBuyStatus;
                        }
                    }
                }
            }


            Payment pay = new Payment();
            pay.RegNo = m_nRegNo;
            pay.PatientName = txtName.Content.ToString();
            byte[] dataMisc = myDB.SerializeList<MiscellaneousItem>(m_lstSelectedMisc);
            if (m_lstSelectedMisc.Count == 0)
                pay.Miscellaneous = null;
            else
                pay.Miscellaneous = dataMisc;
            pay.BalanceAmount = int.Parse(txtBalanceAmount.Text.ToString());
            if(txtPayableAmount.Text == "0")
            {
                pay.TotalAmount = nSelectedPayableAmount;
            }
            else
            {
                pay.TotalAmount=GetTotalAmount(m_lstSelectedMed,m_lstSelectedMisc);
            }

            if (pay.BalanceAmount == 0)
            {
                pay.Status = "Paid";
                pay.PaidAmount = pay.TotalAmount;
            }
            else
            {
                pay.Status = "PWB";
                pay.PaidAmount = pay.TotalAmount - pay.BalanceAmount;
            }
            if (strPaidStatus == "PWB")
                pay.BalancePaid = int.Parse(txtPaidAmount.Text.ToString());
            else
                pay.BalancePaid = 0;
            pay.ConsultDate = selectedDate;
            pay.PaidDate = DateTime.Today.Date;
            pay.CaseId = 0;
            if (nSelectedPaymentId == 0)
            {
                pay.nPaymentId = myDB.GetMaxPaymentId() + 1;
                pay.PrescriptionIssued = "false";
            }
            else
            {
                pay.nPaymentId = nSelectedPaymentId;
                pay.PrescriptionIssued =strSelectedPrescriptionIssued;
            }

            byte[] dataCaseHistory = GetCaseHistoryMedicineData();
            byte[] dataPayment=myDB.SerializeList<Medicine>(m_lstSelectedMed);
            if (m_lstSelectedMed.Count == 0)
                pay.Medicine = null;
            else
                pay.Medicine = dataPayment;

            PaymentCollection objCollection = new PaymentCollection();
            objCollection.RegNo = m_nRegNo;
            objCollection.PatientName = txtName.Content.ToString();
            objCollection.ConsultDate = selectedDate;
            objCollection.PaidDate = DateTime.Today.Date;
            objCollection.PaidAmount= int.Parse(txtPaidAmount.Text.ToString());
            if (bBalancePaid)
            {
                objCollection.BalancePaid = int.Parse(txtPaidAmount.Text.ToString());
                objCollection.Balance = int.Parse(txtBalanceAmount.Text.ToString());
                objCollection.Consultation = 0;
                objCollection.Medicine = 0;
            }
            else
            {
                objCollection.BalancePaid = 0;
                objCollection.Balance = int.Parse(txtBalanceAmount.Text.ToString());
                int nConsultation = 0;
                int nMedicine = 0;
                int nMiscItem = 0;
                for (int i = 0; i < m_lstSelectedMed.Count; i++)
                {
                    if (m_lstSelectedMed[i].MedicineName == "Consultation")
                    {
                        if (m_lstSelectedMed[i].bConcession == false && m_lstSelectedMed[i].bBuyStatus == true)
                        {
                            nConsultation = m_lstSelectedMed[i].Rate;
                        }
                    }
                    else
                    {
                        nMedicine = nMedicine + m_lstSelectedMed[i].Rate;
                    }
                }
                for (int i = 0; i < m_lstSelectedMisc.Count; i++)
                {
                    nMiscItem = nMiscItem + m_lstSelectedMisc[i].Rate;
                }

                objCollection.Consultation = nConsultation;
                objCollection.Medicine = nMedicine;
                objCollection.Miscellaneous = nMiscItem;
               
            }
            objCollection.BillNo = GetBillNo(pay.nPaymentId, pay.Status);
            objCollection.Status = pay.Status;
            if(myDB.GetPaidStatus(pay.nPaymentId, m_nRegNo) == "Paid")
            {
                MessageBox.Show("Already Paid. Press Refresh button to get current update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                Refresh();
                return;
            }

            BillPrintData objBillPrint = new BillPrintData();
            objBillPrint.RegNo = m_nRegNo;
            objBillPrint.BillNo = objCollection.BillNo;
            objBillPrint.Name = objCollection.PatientName;
            objBillPrint.PaymentId = pay.nPaymentId;
            objBillPrint.PaidAmount = objCollection.PaidAmount;
            objBillPrint.BalanceAmount = objCollection.Balance;
            objBillPrint.PaidDate = objCollection.PaidDate;
            objBillPrint.PaidStatus = pay.Status;

            if (myDB.AddPaymentCollection(objCollection))
            {
                if (nSelectedPaymentId == 0)
                {
                    if (myDB.AddPayment(pay))
                    {
                        if (myDB.AddMiscItem(m_nRegNo, PrevPaidDate, objCollection.PaidDate, pay.Miscellaneous))
                        {
                            MessageBox.Show("Amount Paid successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            myDB.AddBillPrintData(objBillPrint);
                            //GetBill(m_nRegNo,pay.nPaymentId,objCollection.BillNo, int.Parse(txtPaidAmount.Text.ToString()));
                            //if(pay.Status == "Paid")
                            //    UpdateBillPaidMedicineStatus(pay.nPaymentId);
                            UpdateStockList();
                            Refresh();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                }//PaymentId=0
                else
                {
                    if (strPaidStatus != "PWB")
                    {
                        if (myDB.UpdatePayment(pay))
                        {
                            if (myDB.UpdateMedicineToCaseHistoryAndPayment(m_nRegNo, nSelectedCaseId, dataCaseHistory, dataPayment, pay.TotalAmount,pay.BalanceAmount,pay.Status,pay.nPaymentId))
                            {
                                if (myDB.AddMiscItem(m_nRegNo, PrevPaidDate, objCollection.PaidDate, pay.Miscellaneous))
                                {
                                    MessageBox.Show("Amount Paid successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                                    myDB.AddBillPrintData(objBillPrint);
                                    //GetBill(m_nRegNo, pay.nPaymentId, objCollection.BillNo, int.Parse(txtPaidAmount.Text.ToString()));
                                    //if (pay.Status == "Paid")
                                    //    UpdateBillPaidMedicineStatus(pay.nPaymentId);
                                    UpdateStockList();
                                    bool isEqual = m_lstSelectedMedOld.SequenceEqual(m_lstSelectedMed, new ListComparerProperty());
                                    if (!isEqual)
                                        myDB.UpdatePrescriptionIssuedStatusToPayment(m_nRegNo, pay.nPaymentId, "false");
                                   
                                    Refresh();
                                    
                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }
                    else
                    {
                        if (myDB.UpdatePaymentStatusForPWBUser(pay))
                        {
                            if (myDB.UpdateMedicineToCaseHistoryAndPayment(m_nRegNo, nSelectedCaseId, dataCaseHistory, dataPayment, pay.TotalAmount, pay.BalanceAmount, pay.Status, pay.nPaymentId))
                            {
                                MessageBox.Show("Amount Paid successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                                myDB.AddBillPrintData(objBillPrint);
                                //GetBill(m_nRegNo, pay.nPaymentId, objCollection.BillNo, int.Parse(txtPaidAmount.Text.ToString()));
                                //if (pay.Status == "Paid")
                                //    UpdateBillPaidMedicineStatus(pay.nPaymentId);
                                UpdateStockList();
                                Refresh();
                                return;
                            }
                            
                        }
                        else
                        {
                            MessageBox.Show("Payment failed. Contact Admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }

                }

            }
            
            }
      
        private void txtRegNo_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtMiscellaneous.Text == "")
            {
                MessageBox.Show("Enter the Miscellaneous item Name", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (txtMiscRs.Text == "")
            {
                MessageBox.Show("Enter the Miscellaneous item Amount", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MiscellaneousItem bObj = new MiscellaneousItem();
            bObj.ItemName = txtMiscellaneous.Text;
            bObj.Rate = int.Parse(txtMiscRs.Text);
            bObj.bBuyStatus = false;
            bObj.bConcession = false;
            bObj.bBill = false;
            m_lstSelectedMisc.Add(bObj);
            int nPrevAmount = 0;
            if (txtPayableAmount.Text != "")
            {
                nPrevAmount = int.Parse(txtPayableAmount.Text);
            }
            LoadDataGrid(m_lstSelectedMed,m_lstSelectedMisc);
            // txtPayableAmount.Text = (nPrevAmount + bObj.Rate).ToString();
            GetPayableAmount();
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (txtMiscellaneous.Text == "")
            {
                MessageBox.Show("Select the  item", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var itemToRemove = m_lstSelectedMisc.SingleOrDefault(r => r.ItemName == txtMiscellaneous.Text);
            if (itemToRemove != null)
            {
                m_lstSelectedMisc.Remove(itemToRemove);
                int nPrevAmount = int.Parse(txtPayableAmount.Text);
                LoadDataGrid(m_lstSelectedMed, m_lstSelectedMisc);
                // txtPayableAmount.Text = (nPrevAmount - itemToRemove.Rate).ToString();
                GetPayableAmount();
            }
               
        }

        private void btnPrescription_Click(object sender, RoutedEventArgs e)
        {
            if(m_nRegNo == 0)
            {
                MessageBox.Show("Select the  Patient MR.No", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DataTable dt = myDB.GetPrescriptionPrintDataFromRegNo(m_nRegNo);
            if (dt.Rows.Count > 0)
            {
                PrintPrescriptionWindow obj = new PrintPrescriptionWindow(m_nRegNo);
                obj.ShowDialog();
            }
            else
            {
                MessageBox.Show("There is no prescription to be take printout. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //int nMaxPaymentId = myDB.GetMaxPaymentId(m_nRegNo);
            //if (nMaxPaymentId == 0)
            //{
            //    MessageBox.Show("There is no case history for selected Patient.Kindly get the prescription after the payment done.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            //    return;
            //}
            //bool bFromPaymentGateway = true;
            //if(nSelectedPaymentId != 0)
            //{
            //    if (CheckPrescriptionAvailable())
            //    {
            //        ReportWindow rpt = new ReportWindow(m_nRegNo, nSelectedPaymentId, bFromPaymentGateway);
            //        rpt.ShowDialog();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Selected Prescription has been printed already. Kindly contact Doctor/Admin to take copy of this Prescription", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            //        return;
            //    }
            //}
            //else
            //{            
            //    if(CheckPrescriptionAvailableForMedicineAloneUser(nMaxPaymentId))
            //    {
            //        ReportWindow rpt = new ReportWindow(m_nRegNo, nMaxPaymentId, bFromPaymentGateway);
            //        rpt.ShowDialog();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Selected Prescription has been printed already. Kindly contact Doctor/Admin to take copy of this Prescription", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            //        return;
            //    }

            //}
           
            
            
        }

        private bool CheckPrescriptionAvailableForMedicineAloneUser(int nPaymentId)
        {
            bool bRet = false;

            DataTable dtMedicinePaymentHistory = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, nPaymentId);
            List<Medicine> lstMedicine = new List<Medicine>();
            if (dtMedicinePaymentHistory.Rows.Count > 0)
            {
                for (int count = 0; count < dtMedicinePaymentHistory.Rows.Count; count++)
                {
                    if (dtMedicinePaymentHistory.Rows[count]["Medicine"] != DBNull.Value)
                    {
                        byte[] val = (byte[])dtMedicinePaymentHistory.Rows[count]["Medicine"];
                        lstMedicine = myDB.DeserializeList<Medicine>(val);
                    }
                }
            }

            for (int i = 0; i < lstMedicine.Count; i++)
            {
                if (lstMedicine[i].MedicineName != "Consultation")
                {
                    if (lstMedicine[i].bPrescription == false)
                    {
                        bRet = true;
                    }
                }
            }

            return bRet;
        }

        private bool CheckPrescriptionAvailable()
        {
            bool bRet = false;
          
                for (int i = 0; i < m_lstSelectedMed.Count; i++)
                {
                    if (m_lstSelectedMed[i].MedicineName != "Consultation")
                    {
                        if (m_lstSelectedMed[i].bPrescription == false)
                        {
                            bRet = true;
                        }
                    }
                }
          
            return bRet;
        } 

        private void GetBill(int nRegNo, int nPaymentId, string strBillNo,int nCurrPaidAmount)
        {
            if (MessageBox.Show("Bill Generated.Do you want to print/view the Bill?", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
                BillReportWindow rpt = new BillReportWindow(nRegNo, nPaymentId, strBillNo, nCurrPaidAmount);
                rpt.ShowDialog();
            }
        }
      
        private void txtMiscRs_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void dataGridMed_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PatientMedicineInfoForPayment obj = dataGridMed.SelectedItem as PatientMedicineInfoForPayment;
            if(obj != null)
            {
                if(obj.bMiscItems)
                {
                    txtMiscellaneous.Text = obj.MedicineName;
                    txtMiscRs.Text = obj.Rate.ToString();
                }
                else
                {
                    txtMiscellaneous.Text = "";
                    txtMiscRs.Text = "";
                }
            }            
        }

        private void btnRefreshOpenFile_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private List<Medicine> GetPrevMedicine(List<Medicine> objInput)
        {
            List<Medicine> m_lstoutput = new List<Medicine>();
            for(int i=0;i< objInput.Count;i++)
            {
                Medicine bObj = new Medicine();
                bObj.SlNo = objInput[i].SlNo;
                bObj.MedicineName = objInput[i].MedicineName;
                bObj.Quantity = objInput[i].Quantity;
                bObj.Rate = objInput[i].Rate;
                bObj.bBuyStatus = objInput[i].bBuyStatus;
                bObj.bBill = objInput[i].bBill;
                bObj.bRejectByPatient = objInput[i].bRejectByPatient;
                bObj.bConcession = objInput[i].bConcession;
                bObj.Frequency = objInput[i].Frequency;
                bObj.Duration = objInput[i].Duration;
                bObj.Notes = objInput[i].Notes;
                bObj.bPrescription = objInput[i].bPrescription;
                bObj.bAddedByNurse = objInput[i].bAddedByNurse;
                m_lstoutput.Add(bObj);
            }
            return m_lstoutput;
        }

        private int GetTotalAmount1(List<Medicine> lstMed, List<MiscellaneousItem> lstMisc)
        {
            int nTotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession == false)
                {
                    if (lstMed[i].bRejectByPatient == false)
                    {
                        nTotal = nTotal + lstMed[i].Rate;
                    }
                }
            }
            for (int i = 0; i < lstMisc.Count; i++)
            {

                nTotal = nTotal + lstMisc[i].Rate;

            }
            return nTotal;
        }

        private void btnAddMedicine_Click(object sender, RoutedEventArgs e)
        {
            List<Medicine> m_lstPrevMed = GetPrevMedicine(m_lstSelectedMed);
            if (GlobalVariables.m_lstGlobalMedicine.Count > 0)
                GlobalVariables.m_lstGlobalMedicine.Clear();

            for (int i = 0; i < m_lstSelectedMed.Count; i++)
            {
                GlobalVariables.m_lstGlobalMedicine.Add(m_lstSelectedMed[i]);
            }
            AddNewMedicine objAdd = new AddNewMedicine();
            if (m_lstSelectedMed.Count > 0)
                m_lstSelectedMed.Clear();
            if (objAdd.ShowDialog()== true)
            {              
                if (GlobalVariables.m_lstGlobalMedicine.Count > 0)
                {
                    for (int i = 0; i < GlobalVariables.m_lstGlobalMedicine.Count; i++)
                    {
                        m_lstSelectedMed.Add(GlobalVariables.m_lstGlobalMedicine[i]);
                    }
                    if(nSelectedPaymentId !=0)
                    {
                        byte[] byteMed = myDB.SerializeList<Medicine>(m_lstSelectedMed);
                        myDB.UpdateMedicineBillStatusToPaymentForPrescription(nSelectedPaymentId, byteMed);
                        myDB.UpdateMedicineBillStatusToCaseHistoryForPrescription(nSelectedPaymentId.ToString(), byteMed);
                        myDB.UpdateMedicineTotalAmountToPayment(nSelectedPaymentId, GetTotalAmount1(m_lstSelectedMed, m_lstSelectedMisc));
                        int index = grd.SelectedIndex;
                        SetDataGrid(m_nRegNo);
                        grd.SelectedIndex = index;
                    }         
                }
            }
            else
            {
                for (int i = 0; i < m_lstPrevMed.Count; i++)
                {
                    m_lstSelectedMed.Add(m_lstPrevMed[i]);
                }
                
            }
            LoadDataGrid(m_lstSelectedMed, m_lstSelectedMisc);
            GetPayableAmount();
        }

        private void GetPayableAmount()
        {
            int nPayableAmount = 0;
            for (int i = 0; i < m_lstSelectedMed.Count; i++)
            {
                if (m_lstSelectedMed[i].bConcession == false)
                    nPayableAmount = nPayableAmount + m_lstSelectedMed[i].Rate;
            }
            for (int i = 0; i < m_lstSelectedMisc.Count; i++)
            {
                if (m_lstSelectedMisc[i].bConcession == false)
                    nPayableAmount = nPayableAmount + m_lstSelectedMisc[i].Rate;
            }
            txtPayableAmount.Text = nPayableAmount.ToString();
            return;
        }

        private void UpdateStockList()
        {
            if (m_lstUncheckedIndex.Count > 0)
            {
                for (int i = 0; i < m_lstUncheckedIndex.Count; i++)
                {
                    if (m_lstSelectedMed[m_lstUncheckedIndex[i]].MedicineName != "Consultation")
                    {
                        int DrugId = myDB.GetDrugsId(m_lstSelectedMed[m_lstUncheckedIndex[i]].MedicineName);
                        int nAvailableStock = myDB.GetDrugsAvailableStockList(DrugId);
                        int nSoldStock = myDB.GetDrugsSoldStockList(DrugId);
                        nAvailableStock = nAvailableStock + m_lstSelectedMed[m_lstUncheckedIndex[i]].Quantity;
                        nSoldStock = nSoldStock - m_lstSelectedMed[m_lstUncheckedIndex[i]].Quantity;
                        myDB.UpdateDrugsStockList(DrugId, nSoldStock, nAvailableStock);
                    }
                }
            }
        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }

        private void btnBill_Click(object sender, RoutedEventArgs e)
        {
            if (m_nRegNo == 0)
            {
                MessageBox.Show("Select the  Patient MR.No", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DataTable dt = myDB.GetBillPrintDataFromRegNo(m_nRegNo);
            if (dt.Rows.Count >0)
            {
                PrintBillWindow obj = new PrintBillWindow(m_nRegNo);
                obj.ShowDialog();
            }
            else
            {
                MessageBox.Show("There is no bill to be take printout. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
           
        }
    }

    class ListComparerProperty : System.Collections.Generic.IEqualityComparer<Medicine>
    {
        public bool Equals(Medicine x, Medicine y)
        {
            if (x.MedicineName == y.MedicineName && x.Quantity == y.Quantity && x.bConcession == y.bConcession && x.Duration== y.Duration && x.Notes == y.Notes && x.Frequency == y.Frequency && x.bBuyStatus == y.bBuyStatus && x.bRejectByPatient == y.bRejectByPatient && x.bBill == y.bBill)
                return true;

            return false;
        }

        public int GetHashCode(Medicine obj)
        {
            return obj.GetHashCode();
        }
    }
}
