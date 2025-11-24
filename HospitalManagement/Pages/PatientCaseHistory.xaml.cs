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
    /// <summary>
    /// Interaction logic for PatientCaseHistory.xaml
    /// </summary>
    public partial class PatientCaseHistory : Page
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        List<string> lstComments = new List<string>();
        DateTime selectedDate = DateTime.Today.Date;
        int nSelectedCaseId = 0;
        int m_nSelectedPaidAmount = 0;
        List<string> lstDrugs = new List<string>();
        List<Medicine> lstSelectedMed = new List<Medicine>();
        List<Medicine> lstSelectedMedPrev = new List<Medicine>();

        List<MedicineGridView> m_lstMedGridView = new List<MedicineGridView>();
        List<MedicineGridView> m_lstMedGridViewPrev = new List<MedicineGridView>();

        CaseHistoryForPatient m_selectedCaseHistory = new CaseHistoryForPatient();
        bool bInit = false;
        string m_strSelectedPaymentId = string.Empty;
        bool bPaidStaus = false;
        public PatientCaseHistory(int nRegNo)
        {
            InitializeComponent();
            m_nRegNo = nRegNo;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            bInit = true;
            LoadDrugs();
            SetDataGrid();
            bInit = false;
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

        private void SetDataGrid()
        {
            if (datagrid.Items.Count > 0)
            {
                datagrid.ItemsSource = null;
            }
            ObservableCollection<CaseHistoryForPatient> collectionCaseHistory = new ObservableCollection<CaseHistoryForPatient>();
            DataTable dt = myDB.GetCaseHistoryFromRegNo(m_nRegNo);

            var list = new CaseHistoryForPatient[dt.Rows.Count];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                collectionCaseHistory.Add(new CaseHistoryForPatient()
                {
                    SerialNo = i + 1,
                    MainComplaint = dt.Rows[i]["MainComment"].ToString(),
                    DateOfConsulting = dt.Rows[i]["ConsultDate"].ToString(),
                    PaymentId= dt.Rows[i]["PaymentId"].ToString(),
                    CaseId = int.Parse(dt.Rows[i]["CaseId"].ToString()),
                });
                lstComments.Add(dt.Rows[i]["SubComment"].ToString());
            }
            datagrid.ItemsSource = collectionCaseHistory;
            datagrid.Items.Refresh();

        }
       

        private void Run_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void Run_MouseEnter(object sender, MouseEventArgs e)
        {

        }
        private void ClearAll()
        {
            txtComments.Text = "";
            txtMainComplaint.Text = "";
            txtHeight.Text = "";
            txtWeight.Text = "";
            txtHeadCir.Text ="";
            //txtHCFA.Text = "";
            //txtHFA.Text = "";
            //txtWFA.Text = "";
            this.dataGridMed.ItemsSource = null;
            dataGridMed.Items.Refresh();
        }

       
        public void FillControls(CaseHistoryForPatient objCaseHistory)
        {
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);
            selectedDate = Convert.ToDateTime(objCaseHistory.DateOfConsulting);
            nSelectedCaseId = objCaseHistory.CaseId;
            DataTable dt = myDB.GetCaseHistoryFromCaseId(m_nRegNo, nSelectedCaseId);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                txtComments.Text = dt.Rows[i]["SubComment"].ToString();
                txtMainComplaint.Text = dt.Rows[i]["MainComment"].ToString();
                txtHeight.Text = dt.Rows[i]["Height"].ToString();
                txtWeight.Text = dt.Rows[i]["Width"].ToString();
                txtHeadCir.Text = dt.Rows[i]["HeadCir"].ToString();
                //txtHCFA.Text = myDB.GetHCFA((Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dt.Rows[i]["HeadCir"].ToString()), 1), objPatient.m_Gender);
                //txtHFA.Text = myDB.GetHFA((Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dt.Rows[i]["Height"].ToString()), 1), objPatient.m_Gender);
                //txtWFA.Text = myDB.GetWFA((Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()).Date - objPatient.m_DOB.Date).Days, Math.Round(decimal.Parse(dt.Rows[i]["Width"].ToString()), 1), objPatient.m_Gender);
                if(dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    lstSelectedMed = myDB.DeserializeList<Medicine>(val);
                    lstSelectedMedPrev= myDB.DeserializeList<Medicine>(val);
                    m_lstMedGridView = ConvertMedicineToGridView(lstSelectedMed);
                    m_lstMedGridViewPrev= ConvertMedicineToGridView(lstSelectedMedPrev);
                    LoadDataGrid(m_lstMedGridView);
                }                
            }
        }


        private void datagrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bInit = true;
            m_selectedCaseHistory = datagrid.SelectedItem as CaseHistoryForPatient;
            if(m_selectedCaseHistory != null)
            {
                FillControls(m_selectedCaseHistory);
                m_strSelectedPaymentId = m_selectedCaseHistory.PaymentId;
                string[] tokens = m_strSelectedPaymentId.ToString().Split('-');
                m_nSelectedPaidAmount = myDB.GetPaidAmount(m_selectedCaseHistory.CaseId, int.Parse(tokens[tokens.Length-1]));
                if(myDB.GetPaidStatus(int.Parse(tokens[tokens.Length - 1]), m_nRegNo) == "Paid")
                {
                    bPaidStaus = true;
                }
                else
                {
                    bPaidStaus = false;
                }
            }
             
            bInit = false;
        }


        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void LoadDataGrid(List<MedicineGridView> lstMedicine)
        {
            bInit = true;
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }
            ObservableCollection<MedicineGridView> collectionMedicine = new ObservableCollection<MedicineGridView>();
            for (int i = 0; i < lstMedicine.Count; i++)
            {
                collectionMedicine.Add(new MedicineGridView()
                {
                    SlNo = i + 1,
                    MedicineName = lstMedicine[i].MedicineName,
                    Quantity = lstMedicine[i].Quantity,
                    bBuyStatus= lstMedicine[i].bBuyStatus,
                    bBill= lstMedicine[i].bBill,
                    bRejectByPatient= lstMedicine[i].bRejectByPatient,
                    bConcession = lstMedicine[i].bConcession,
                    Frequency=lstMedicine[i].Frequency,
                    Duration=lstMedicine[i].Duration,
                    Notes=lstMedicine[i].Notes,
                    AvailableStock= lstMedicine[i].AvailableStock,
                    SoldStock= lstMedicine[i].SoldStock,
                    TotalStock= lstMedicine[i].TotalStock,
                    bEnableQuantity= lstMedicine[i].bEnableQuantity,
                    DrugId= lstMedicine[i].DrugId,
                    bPrescription= lstMedicine[i].bPrescription,
                    bAddedByNurse= lstMedicine[i].bAddedByNurse
                });
            }
            dataGridMed.ItemsSource = collectionMedicine;
            dataGridMed.Items.Refresh();
            bInit = false;
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Medicine bObj = new Medicine();
            bObj.SlNo = lstSelectedMed.Count + 1;
            bObj.MedicineName = autoSuggestionListconrol.autoTextBox.Text.ToString();
            if (bObj.MedicineName == "")
                return;
            if (lstSelectedMed.Exists(x => x.MedicineName == bObj.MedicineName))
            {
                int currIndex = lstSelectedMed.FindIndex(x => x.MedicineName == bObj.MedicineName);
                if (currIndex != -1)
                {
                    if(lstSelectedMed[currIndex].bBuyStatus != true)
                    {
                        MessageBox.Show("Selected Drug already added.So you can change the quantity as per your needs.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }           
            }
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
            bObj.bRejectByPatient = false;
            bObj.Frequency = "";
            bObj.Duration = "";
            bObj.Notes = "";
            bObj.bPrescription = false;
            bObj.bAddedByNurse = false;


            MedicineGridView bObjView = new MedicineGridView();
            bObjView.SlNo = m_lstMedGridView.Count + 1;
            bObjView.MedicineName = bObj.MedicineName;
            bObjView.Quantity = 1;
            bObjView.Rate = bObj.Rate;
            bObjView.bBuyStatus = false;
            bObjView.bBill = false;
            bObjView.bRejectByPatient = false;
            bObjView.bPrescription = false;
            bObjView.bConcession = false;
            bObjView.Frequency = "";
            bObjView.Duration = "";
            bObjView.Notes = "";
            bObjView.bAddedByNurse = false;
            bObjView.DrugId = myDB.GetDrugsId(bObj.MedicineName);
            bObjView.AvailableStock = myDB.GetDrugsAvailableStockList(bObjView.DrugId);
            bObjView.SoldStock = myDB.GetDrugsSoldStockList(bObjView.DrugId);
            bObjView.TotalStock = myDB.GetDrugsTotalStockList(bObjView.DrugId);
            if (bObjView.AvailableStock == 0)
            {
                MessageBox.Show("The selected item has no Stock Available.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
                bObjView.bEnableQuantity = true;
            lstSelectedMed.Add(bObj);
            m_lstMedGridView.Add(bObjView);
            LoadDataGrid(m_lstMedGridView);
        }

        private void btnMedClose_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = dataGridMed.SelectedItem;
            int index = dataGridMed.SelectedIndex;
            if (selectedItem != null)
            {
                lstSelectedMed.RemoveAt(index);
                m_lstMedGridView.RemoveAt(index);
                for (int i = 0; i < lstSelectedMed.Count; i++)
                {
                    Medicine b = lstSelectedMed[i];
                    b.SlNo = i + 1;

                    MedicineGridView bView = m_lstMedGridView[i];
                    bView.SlNo = i + 1;
                }
                LoadDataGrid(m_lstMedGridView);
            }
        }


        private void intupNumeric_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (!bInit)
            {
                int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
                if (currentRowIndex >= 0)
                {
                    var selectedVal = (Xceed.Wpf.Toolkit.IntegerUpDown)sender;
                    lstSelectedMed[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                    m_lstMedGridView[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                    lstSelectedMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), lstSelectedMed[currentRowIndex].MedicineName);
                    m_lstMedGridView[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstMedGridView[currentRowIndex].MedicineName);

                }
            }
         }

        private void txtHeight_KeyUp(object sender, KeyEventArgs e)
        {
            //if (txtHeight.Text == "")
            //{
            //    txtHFA.Text = "";
            //    return;
            //}
            //Patient objPatient = new Patient();
            //objPatient = myDB.GetPatientInfo(m_nRegNo);
            //txtHFA.Text = myDB.GetHFA((DateTime.Today.Date - objPatient.m_DOB.Date).Days, Math.Round(Convert.ToDecimal(txtHeight.Text.ToString()), 1), objPatient.m_Gender);
        }

        private void txtWeight_KeyUp(object sender, KeyEventArgs e)
        {
            //if (txtWeight.Text == "")
            //{
            //    txtWFA.Text = "";
            //    return;
            //}

            //Patient objPatient = new Patient();
            //objPatient = myDB.GetPatientInfo(m_nRegNo);
            //txtWFA.Text = myDB.GetWFA((DateTime.Today.Date - objPatient.m_DOB.Date).Days, Math.Round(Convert.ToDecimal(txtWeight.Text.ToString()), 1), objPatient.m_Gender);
        }

        private void txtHeadCir_KeyUp(object sender, KeyEventArgs e)
        {
            //if (txtHeadCir.Text == "")
            //{
            //    txtHCFA.Text = "";
            //    return;
            //}
            //Patient objPatient = new Patient();
            //objPatient = myDB.GetPatientInfo(m_nRegNo);
            //txtHCFA.Text = myDB.GetHCFA((DateTime.Today.Date - objPatient.m_DOB.Date).Days, Math.Round(Convert.ToDecimal(txtHeadCir.Text.ToString()), 1), objPatient.m_Gender);
        }

      
       
        private int GetPrevTotalAmount(List<Medicine> lstMed)
        {
            int nTotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession == false)
                {
                    if (lstMed[i].bRejectByPatient == false)
                    {
                        if (lstMed[i].bBuyStatus == true)
                        {
                            nTotal = nTotal + lstMed[i].Rate;
                        }
                    }
                }
            }
            return nTotal;    
    }
        private int GetCurrTotalAmount(List<Medicine> lstMed)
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
            return nTotal;
        }

        public List<Medicine> GetNewlyAddedMedicine(List<Medicine> lstInputMedicine)
        {
            List<Medicine> lstNewMed = new List<Medicine>();
            for(int i=0;i< lstInputMedicine.Count;i++)
            {
                if(lstInputMedicine[i].bConcession == false)
                {
                    if (lstInputMedicine[i].bBuyStatus == false)
                    {
                        if (lstInputMedicine[i].bRejectByPatient == false)
                        {
                            lstNewMed.Add(lstInputMedicine[i]);
                        }
                    }
                        
                }
               
            }
            return lstNewMed;
        }

        private int GetTotalAmount(List<Medicine> lstMed)
        {
            int nTotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession != true)
                {
                    if(lstMed[i].bRejectByPatient == false)
                    {
                        nTotal = nTotal + (lstMed[i].Rate);
                    }
                    
                }
                   
            }
            return nTotal;
        }

        public bool AddPayment(List<Medicine> lstNewMedicine)
        {
            bool bRet = false; 
            Payment pay = new Payment();
            pay.RegNo = m_nRegNo;
            pay.PatientName = myDB.GetPatientName(m_nRegNo);
            pay.PaidDate = DateTime.Today.Date;
            byte[] data = myDB.SerializeList<Medicine>(lstNewMedicine);
            pay.Medicine = data;
            pay.Status = "NP";
            pay.BalanceAmount = 0;
            pay.PaidAmount = 0;
            pay.Miscellaneous = null;
            pay.nPaymentId = myDB.GetMaxPaymentId() + 1;
            pay.TotalAmount = GetTotalAmount(lstNewMedicine);
            pay.ConsultDate = DateTime.Today.Date;
            pay.BalancePaid = 0;
            pay.CaseId = 0;
            pay.PrescriptionIssued = "false";
            if (!myDB.AddPayment(pay))
            {
                bRet = false;
            }
            else
                bRet = true;
            return bRet;
        }

        

        private void UpdatePaidStatusPatientCaseHistory()
        {
            List<Medicine> lstNewlyAddedMed = GetNewlyAddedMedicine(lstSelectedMed);
            Payment pay = new Payment();
            pay.RegNo = m_nRegNo;
            pay.PatientName = myDB.GetPatientName(m_nRegNo);
            pay.PaidDate = DateTime.Today.Date;
            byte[] data = myDB.SerializeList<Medicine>(lstNewlyAddedMed);
            pay.Medicine = data;
            pay.Status = "NP";
            pay.BalanceAmount = 0;
            pay.PaidAmount = 0;
            pay.Miscellaneous = null;
            pay.nPaymentId = myDB.GetMaxPaymentId() + 1;
            pay.TotalAmount = GetTotalAmount(lstNewlyAddedMed);
            pay.ConsultDate = DateTime.Today.Date;
            pay.BalancePaid = 0;
            pay.CaseId = nSelectedCaseId;
            pay.PrescriptionIssued = "false";
            if (!myDB.AddPayment(pay))
            {
                MessageBox.Show("Payment Could not be added.Kindly check", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            string strNewPaymentId = m_strSelectedPaymentId+"-"+ pay.nPaymentId;
            byte[] dataNew = myDB.SerializeList<Medicine>(lstSelectedMed);
            if (myDB.UpdateCaseHistoryFromCaseId(nSelectedCaseId, m_nRegNo, selectedDate, txtMainComplaint.Text.ToString(), txtComments.Text.ToString(), decimal.Parse(txtHeight.Text.ToString()), decimal.Parse(txtWeight.Text.ToString()), decimal.Parse(txtHeadCir.Text.ToString()), dataNew, strNewPaymentId))
            {
                MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateStockList();
                SetDataGrid();
            }         
            else
                MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void UpdatePWBStatusPatientCaseHistory()
        {
            string[] tokens = m_strSelectedPaymentId.ToString().Split('-');
            int nNewTotal = 0;
            int nPrevTotal = 0;
            int nNewBalance = 0;
            List<Medicine> lstNewlyAddedMed = GetNewlyAddedMedicine(lstSelectedMed);
            nNewTotal = GetCurrTotalAmount(lstSelectedMed);
            nPrevTotal = GetPrevTotalAmount(lstSelectedMedPrev);
            // nNewBalance = GetTotalAmount(lstNewlyAddedMed) + myDB.GetBalanceAmountFromPaymentId(int.Parse(tokens[tokens.Length - 1]));
            nNewBalance = nNewTotal -myDB.GetPaidAmount(nSelectedCaseId, int.Parse(tokens[tokens.Length - 1]));
            byte[] dataNew = myDB.SerializeList<Medicine>(lstSelectedMed);
            if (myDB.UpdateNewMedicineToPaymentFromCaseHistory(m_nRegNo, int.Parse(tokens[tokens.Length - 1]), dataNew, nNewTotal, nNewBalance, 0, "PWB"))
            {
                if (myDB.UpdateCaseHistoryFromCaseId(nSelectedCaseId, m_nRegNo, selectedDate, txtMainComplaint.Text.ToString(), txtComments.Text.ToString(), decimal.Parse(txtHeight.Text.ToString()), decimal.Parse(txtWeight.Text.ToString()), decimal.Parse(txtHeadCir.Text.ToString()), dataNew,m_strSelectedPaymentId))
                {
                    MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateStockList();
                    SetDataGrid();
                    if (lstNewlyAddedMed.Count != 0)
                        myDB.UpdatePrescriptionIssuedStatusToPayment(m_nRegNo, int.Parse(tokens[tokens.Length - 1]), "false");
                }

                else
                    MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteNewPaymentId(int nPaymentId)
        {
            if(myDB.DeletePayment(nPaymentId))
            {

            }
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {  
            if(m_selectedCaseHistory == null)
            {
                MessageBox.Show("Kindly select the case history", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (m_selectedCaseHistory.CaseId == 0)
            {
                MessageBox.Show("Case history should be selected", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            string[] tokens = m_strSelectedPaymentId.ToString().Split('-');
            if (m_nSelectedPaidAmount != 0)
            {            
                int nCurrPaidAmount = myDB.GetPaidAmount(m_selectedCaseHistory.CaseId, int.Parse(tokens[tokens.Length - 1]));
                if(nCurrPaidAmount != m_nSelectedPaidAmount)
                {
                    MessageBox.Show("Selected case History has been modified.Kindly press refresh button and update the changes.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }
            if (MessageBox.Show("Do you want to Update the changes?", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
                bool isEqual = lstSelectedMedPrev.SequenceEqual(lstSelectedMed, new ListComparer());
                byte[] data = myDB.SerializeList<Medicine>(lstSelectedMed);
                if (isEqual)
                {
                    if (myDB.UpdateCaseHistoryFromCaseId(nSelectedCaseId, m_nRegNo, selectedDate, txtMainComplaint.Text.ToString(), txtComments.Text.ToString(), decimal.Parse(txtHeight.Text.ToString()), decimal.Parse(txtWeight.Text.ToString()), decimal.Parse(txtHeadCir.Text.ToString()), data, m_strSelectedPaymentId))
                        MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    else
                        MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else//Not Equal
                {
                    List<Medicine> lstNewlyAddedMed = GetNewlyAddedMedicine(lstSelectedMed);
                    byte[] newData = myDB.SerializeList<Medicine>(lstNewlyAddedMed);
                    string strStatus = myDB.GetPaidStatus(int.Parse(tokens[tokens.Length - 1]), m_nRegNo);
                    if (strStatus == "NP")
                    {
                        if(lstNewlyAddedMed.Count == 0)
                        {
                            string strNewPaymentId = string.Empty;
                            string strVal = "-" + tokens[tokens.Length - 1];
                            int index1 = m_strSelectedPaymentId.IndexOf(strVal);
                            if (index1 != -1)
                            {
                                strNewPaymentId = m_strSelectedPaymentId.Remove(index1);
                            }
                            else
                            {
                                // "from" not found
                                strNewPaymentId = m_strSelectedPaymentId;
                            }
                            if (myDB.UpdateCaseHistoryFromCaseId(nSelectedCaseId, m_nRegNo, selectedDate, txtMainComplaint.Text.ToString(), txtComments.Text.ToString(), decimal.Parse(txtHeight.Text.ToString()), decimal.Parse(txtWeight.Text.ToString()), decimal.Parse(txtHeadCir.Text.ToString()), data, strNewPaymentId))
                            {
                                if (myDB.DeletePayment(int.Parse(tokens[tokens.Length - 1])))
                                {
                                    MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                                    UpdateStockList();
                                }
                                else
                                {
                                    MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }

                            else
                                MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        else
                        {

                            if (myDB.UpdateCaseHistoryFromCaseId(nSelectedCaseId, m_nRegNo, selectedDate, txtMainComplaint.Text.ToString(), txtComments.Text.ToString(), decimal.Parse(txtHeight.Text.ToString()), decimal.Parse(txtWeight.Text.ToString()), decimal.Parse(txtHeadCir.Text.ToString()), data, m_strSelectedPaymentId))
                            {
                                if (myDB.UpdatePaymentForCaseHistory1(m_nRegNo, int.Parse(tokens[tokens.Length - 1]), newData, GetCurrTotalAmount(lstNewlyAddedMed), strStatus))
                                {
                                    MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                                    UpdateStockList();
                                    myDB.UpdatePrescriptionIssuedStatusToPayment(m_nRegNo, int.Parse(tokens[tokens.Length - 1]), "false");
                                }
                                else
                                {
                                    MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }

                            else
                                MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        
                    }
                    else if (strStatus == "Paid")
                    {
                        UpdatePaidStatusPatientCaseHistory();
                    }
                    else if (strStatus == "PWB")
                    {
                        UpdatePWBStatusPatientCaseHistory();
                    }
                }

                }
        }
        
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            bPaidStaus = false;
            if (nSelectedCaseId ==0)
            {
                MessageBox.Show("Case history should be selected", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show("Do you want to Delete the selected case history", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
                if (myDB.DeleteCaseHistoryFromCaseId(nSelectedCaseId))
                {
                    MessageBox.Show("Deleted Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                    SetDataGrid();
                    ClearAll();
                }
                    
                else
                    MessageBox.Show("Failed to Delete", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
        }

        private int CalcualteRate(int nQuantity, string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
        }

        private void txtDuration_TextChanged(object sender, TextChangedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (TextBox)sender;
                lstSelectedMed[currentRowIndex].Duration = selectedVal.Text;
                m_lstMedGridView[currentRowIndex].Duration = selectedVal.Text;
            }
        }

        private void txtFrequency_TextChanged(object sender, TextChangedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (TextBox)sender;
                lstSelectedMed[currentRowIndex].Frequency = selectedVal.Text;
                m_lstMedGridView[currentRowIndex].Frequency = selectedVal.Text;
            }
        }

        private void txtNotes_TextChanged(object sender, TextChangedEventArgs e)
        {
            int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
            if (currentRowIndex >= 0)
            {
                var selectedVal = (TextBox)sender;
                lstSelectedMed[currentRowIndex].Notes = selectedVal.Text;
                m_lstMedGridView[currentRowIndex].Notes = selectedVal.Text;
            }
        }

        private void btnReport_Click(object sender, RoutedEventArgs e)
        {
            bPaidStaus = false;
            string[] tokens = m_strSelectedPaymentId.ToString().Split('-');
            for(int i=0; i< tokens.Length;i++)
            {
                ReportWindow rpt = new ReportWindow(m_nRegNo, int.Parse(tokens[i].ToString()), false);
                rpt.ShowDialog();
            }
            
        }

        private List<MedicineGridView> ConvertMedicineToGridView(List<Medicine> lstInputMed)
        {
            List<MedicineGridView> lstOutput = new List<MedicineGridView>();
            for(int i=0;i<lstInputMed.Count;i++)
            {
                MedicineGridView bObjView = new MedicineGridView();
                bObjView.SlNo = lstInputMed[i].SlNo;
                bObjView.MedicineName = lstInputMed[i].MedicineName;
                bObjView.Quantity = lstInputMed[i].Quantity;
                bObjView.Rate = lstInputMed[i].Rate;
                bObjView.bBuyStatus = lstInputMed[i].bBuyStatus;
                bObjView.bBill = lstInputMed[i].bBill;
                bObjView.bRejectByPatient = lstInputMed[i].bRejectByPatient;
                bObjView.bPrescription = lstInputMed[i].bPrescription;
                bObjView.bConcession = lstInputMed[i].bConcession;
                bObjView.Frequency = lstInputMed[i].Frequency;
                bObjView.Duration = lstInputMed[i].Duration;
                bObjView.Notes = lstInputMed[i].Notes;
                bObjView.bAddedByNurse = lstInputMed[i].bAddedByNurse;
                bObjView.DrugId = myDB.GetDrugsId(lstInputMed[i].MedicineName);
                if(bObjView.DrugId !=0)
                {
                    bObjView.AvailableStock = myDB.GetDrugsAvailableStockList(bObjView.DrugId);
                    bObjView.SoldStock = myDB.GetDrugsSoldStockList(bObjView.DrugId);
                    bObjView.TotalStock = myDB.GetDrugsTotalStockList(bObjView.DrugId);
                }
                else
                {
                    bObjView.AvailableStock = 0;
                    bObjView.SoldStock = 0;
                    bObjView.TotalStock = 0;
                }
                
                if (bObjView.AvailableStock == 0)
                {
                    bObjView.bEnableQuantity = false;
                }
                else
                    bObjView.bEnableQuantity = true;
                lstOutput.Add(bObjView);
            }
            return lstOutput;
        }

        private void UpdateStockList()
        {
            int nSoldStock = 0;
            int nAvailableStock = 0;
            for (int i = 0; i < m_lstMedGridView.Count; i++)
            {
                nSoldStock = 0;
                nAvailableStock = 0;
                if (m_lstMedGridView[i].MedicineName != "Consultation")
                {
                    MedicineGridView result = m_lstMedGridViewPrev.Find(x => x.DrugId == m_lstMedGridView[i].DrugId);
                    if (result == null) //Newly added Medicine
                    {
                        nSoldStock = m_lstMedGridView[i].SoldStock + m_lstMedGridView[i].Quantity;
                        nAvailableStock = m_lstMedGridView[i].AvailableStock - m_lstMedGridView[i].Quantity;
                    }
                    else
                    {
                        if (result.Quantity == m_lstMedGridView[i].Quantity) //Equal
                        {
                            nSoldStock = m_lstMedGridView[i].SoldStock;
                            nAvailableStock = m_lstMedGridView[i].AvailableStock;
                        }
                        else if (result.Quantity < m_lstMedGridView[i].Quantity)//add quantity
                        {
                            nSoldStock = m_lstMedGridView[i].SoldStock + (m_lstMedGridView[i].Quantity - result.Quantity);
                            nAvailableStock = m_lstMedGridView[i].AvailableStock - (m_lstMedGridView[i].Quantity - result.Quantity);
                        }
                        else if (result.Quantity > m_lstMedGridView[i].Quantity)// subtract quantity
                        {
                            nSoldStock = m_lstMedGridView[i].SoldStock - (result.Quantity - m_lstMedGridView[i].Quantity);
                            nAvailableStock = m_lstMedGridView[i].AvailableStock + (result.Quantity - m_lstMedGridView[i].Quantity);
                        }
                    }
                    myDB.UpdateDrugsStockList(m_lstMedGridView[i].DrugId, nSoldStock, nAvailableStock);
                }

            }//for loop end

            ///Deleted MEdicine
            for (int i = 0; i < m_lstMedGridViewPrev.Count; i++)
            {
                nSoldStock = 0;
                nAvailableStock = 0;
                if (m_lstMedGridViewPrev[i].MedicineName != "Consultation")
                {
                    MedicineGridView result = m_lstMedGridView.Find(x => x.DrugId == m_lstMedGridViewPrev[i].DrugId);
                    if (result == null)
                    {
                        nSoldStock = m_lstMedGridViewPrev[i].SoldStock - m_lstMedGridViewPrev[i].Quantity;
                        nAvailableStock = m_lstMedGridViewPrev[i].AvailableStock + m_lstMedGridViewPrev[i].Quantity;
                        myDB.UpdateDrugsStockList(m_lstMedGridViewPrev[i].DrugId, nSoldStock, nAvailableStock);
                    }
                    
                }
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (m_selectedCaseHistory != null)
            {
                FillControls(m_selectedCaseHistory);
                m_strSelectedPaymentId = m_selectedCaseHistory.PaymentId;
                string[] tokens = m_strSelectedPaymentId.ToString().Split('-');
                m_nSelectedPaidAmount = myDB.GetPaidAmount(m_selectedCaseHistory.CaseId, int.Parse(tokens[tokens.Length - 1]));
                if (myDB.GetPaidStatus(int.Parse(tokens[tokens.Length - 1]), m_nRegNo) == "Paid")
                {
                    bPaidStaus = true;
                }
                else
                {
                    bPaidStaus = false;
                }
            }
        }

        private void datagrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }

    class ListComparer : System.Collections.Generic.IEqualityComparer<Medicine>
    {
        public bool Equals(Medicine x, Medicine y)
        {
            if (x.MedicineName == y.MedicineName && x.Quantity == y.Quantity)
                return true;

            return false;
        }

        public int GetHashCode(Medicine obj)
        {
            return obj.GetHashCode();
        }
    }
}
