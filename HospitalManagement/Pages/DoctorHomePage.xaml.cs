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

using System.Collections.ObjectModel;
using HospitalManagement.Communication;
using System.Text.RegularExpressions;
using System.Data;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.IO;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for DoctorHomePage.xaml
    /// </summary>
    public partial class DoctorHomePage : Page
    {
        ConnectDB myDB = new ConnectDB();
        public string m_strName = string.Empty;
        int m_nRegNo = 0;
        List<string> lstDrugs = new List<string>();
        List<Medicine> m_lstMed = new List<Medicine>();
        List<MedicineGridView> m_lstMedGridView = new List<MedicineGridView>();
        bool bInit = false;
        int nNewPaymentId = 0;
        public DoctorHomePage(int nRegNo,string strName)
        {
            m_nRegNo = nRegNo;
            m_strName = strName;
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            bInit = true;
            //UpdateMeasurementSD();
            LoadDrugs();
            bInit = false;
            EnableDisableControls(false);
        }

       
        private void txtMainComplaint_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void txtComments_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void txtComments_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

        }


        private bool SaveHistory()
        {
            CaseHistory objCase = new CaseHistory();
            objCase.RegNo = m_nRegNo;
            objCase.MainComplaint = txtMainComplaint.Text;
            objCase.SubComplaint = txtComments.Text;
            objCase.Height = Convert.ToDecimal(txtHeight.Text.ToString());
            objCase.Weight = Convert.ToDecimal(txtWeight.Text.ToString());
            objCase.DateOfConsulting = DateTime.Now.ToString();
            objCase.HC = Convert.ToDecimal(txtHeadCir.Text.ToString());
            objCase.PaymentId = nNewPaymentId.ToString();
            byte[] data = myDB.SerializeList<Medicine>(m_lstMed);
            objCase.Medicine = data;         
            if (myDB.AddCaseHistory(objCase))
            {
                if (myDB.UpdateCaseIdToPayment(nNewPaymentId, myDB.GetCaseIdFromPaymentId(m_nRegNo, nNewPaymentId.ToString())))
                {
                    return true;
                }      
            }
            //List<Medicine> myList2 = myDB.DeserializeList<Medicine>(objCase.Medicine);
            return false;
        }
        private void AddConsulation()
        {
            Medicine bObj = new Medicine();
            bObj.SlNo = m_lstMed.Count + 1;
            bObj.MedicineName = "Consultation";
            bObj.Quantity = 1;
            bObj.Rate = 150;
            bObj.bBuyStatus = false;
            bObj.bConcession = false;
            bObj.bBill = false;
            bObj.bRejectByPatient = false;
            bObj.Frequency = "";
            bObj.Duration = "";
            bObj.Notes = "";
            bObj.bPrescription = false;
            bObj.bAddedByNurse = false;
            m_lstMed.Add(bObj);
        }
        private bool AddPayment(int nRegNo)
        {
            bool bRet = false;
            Payment pay = new Payment();
            pay.RegNo = m_nRegNo;
            pay.PatientName = m_strName;
            pay.PaidDate = DateTime.Today.Date;
            AddConsulation();
            byte[] data = myDB.SerializeList<Medicine>(m_lstMed);
            pay.Medicine = data;
            pay.Status = "NP";
            pay.BalanceAmount = 0;
            pay.PaidAmount = 0;
            pay.Miscellaneous = null;
            pay.nPaymentId = myDB.GetMaxPaymentId()+1;
            pay.TotalAmount = GetTotalAmount(m_lstMed);
            pay.ConsultDate= DateTime.Today.Date;
            pay.BalancePaid = 0;
            pay.CaseId = 0;
            pay.PrescriptionIssued ="false";
            nNewPaymentId = pay.nPaymentId;
            if (!myDB.AddPayment(pay))
            {
                bRet=false;
            }
            else
                bRet = true;
            return bRet;
        }

        private int GetTotalAmount(List<Medicine> lstMed)
        {
            int nTotal = 0;
            for(int i=0;i< lstMed.Count;i++)
            {
                if (lstMed[i].bConcession != true)
                    nTotal = nTotal + (lstMed[i].Rate);
            }
            return nTotal;
        }

        private void btnCloseFile_Click(object sender, RoutedEventArgs e)
        {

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
                    MedicineGridView bView = m_lstMedGridView[i];
                    bView.SlNo = i + 1;
                }
                LoadDataGrid();
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Medicine bObj = new Medicine();
            bObj.SlNo = m_lstMed.Count + 1;
            bObj.MedicineName = autoSuggestionListconrol.autoTextBox.Text.ToString();
            if (bObj.MedicineName == "")
                return;
            if (m_lstMed.Exists(x => x.MedicineName == bObj.MedicineName))
            {
                MessageBox.Show("Selected Drug already added.So you can change the quantity as per your needs.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!myDB.CheckAlreadDrugItemExist(bObj.MedicineName))
            {
                MessageBox.Show("Invalid Drugs Name.Contact admin", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            bObj.Quantity = 1;
            bObj.Rate= CalcualteRate(1, bObj.MedicineName);
            bObj.bBuyStatus = false;
            bObj.bBill = false;
            bObj.bRejectByPatient = false;
            bObj.bConcession = false;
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
            m_lstMed.Add(bObj);
            m_lstMedGridView.Add(bObjView);
            LoadDataGrid();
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

        private void intupNumeric_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (!bInit)
            {
                int currentRowIndex = dataGridMed.Items.IndexOf(dataGridMed.CurrentItem);
                if (currentRowIndex >= 0)
                {
                    var selectedVal = (Xceed.Wpf.Toolkit.IntegerUpDown)sender;
                    m_lstMed[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                    m_lstMedGridView[currentRowIndex].Quantity = int.Parse(selectedVal.Text);
                    m_lstMed[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstMed[currentRowIndex].MedicineName);
                    m_lstMedGridView[currentRowIndex].Rate = m_lstMed[currentRowIndex].Rate;
                }
            }
        }

        private int CalcualteRate(int nQuantity,string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
        }

        private void UpdateStockList()
        {
            for (int i = 0; i < m_lstMedGridView.Count; i++)
            {
                int nSoldStock = m_lstMedGridView[i].SoldStock + m_lstMedGridView[i].Quantity;
                int nAvailableStock = m_lstMedGridView[i].AvailableStock - m_lstMedGridView[i].Quantity;
                myDB.UpdateDrugsStockList(m_lstMedGridView[i].DrugId, nSoldStock, nAvailableStock);
            }
        }

        private void AddOpenFile()
        {
            TimeSpan theTime = DateTime.Now.TimeOfDay;
            string fHeight = string.Empty;
            string fWeight = string.Empty;
            string fHeadCir = string.Empty;
            
            fHeight = txtHeight.Text.ToString();
            fWeight = txtWeight.Text.ToString();
            fHeadCir = txtHeadCir.Text.ToString();
            string strIntime = DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString();

            if (myDB.AddOpenFile(m_nRegNo, m_strName, "Open", DateTime.Today.Date, "", theTime, fHeight, fWeight, fHeadCir))
            {
                myDB.UpdateOpenFileForAppointment(m_nRegNo);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if(txtMainComplaint.Text =="")
            {
                MessageBox.Show("Enter the main Complaint.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (txtHeight.Text.ToString() == "")
            {
                MessageBox.Show("Please enter the Height", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (txtWeight.Text.ToString() == "")
            {
                MessageBox.Show("Please enter the Weight", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (txtHeadCir.Text.ToString() == "")
            {
                MessageBox.Show("Please enter the Head Circumtance", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                if (AddPayment(m_nRegNo))
                {
                    if (SaveHistory())
                    {
                        //if (!myDB.UpdateOpenFile(m_nRegNo, "Close"))
                        //{
                        //    return;
                        //}

                        AddOpenFile();

                        MessageBox.Show("File saved Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        UpdateStockList();
                        EnableDisableControls(false);
                    }
                    else
                    {
                        myDB.DeletePayment(nNewPaymentId);
                        MessageBox.Show("Failed to save.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        btnSave.IsEnabled = true;
                        btnReport.IsEnabled = true;
                        btnAdd.IsEnabled = false;
                    }
                }
            }
            catch(Exception ex)
            {
                myDB.DeletePayment(nNewPaymentId);
                myDB.DeleteCaseHistoryFromPaymentId(nNewPaymentId.ToString());
                MessageBox.Show("Failed to save.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                btnSave.IsEnabled = true;
                btnReport.IsEnabled = true;
                btnAdd.IsEnabled = false;
                return;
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

        private void btnReport_Click(object sender, RoutedEventArgs e)
        {
            int nCaseId = myDB.GetCaseIdFromPaymentId(m_nRegNo,nNewPaymentId.ToString());
            ReportWindow rpt = new ReportWindow(m_nRegNo, nCaseId,false);
            rpt.ShowDialog();
        }

        private void autoSuggestionListconrol_PreviewKeyDown(object sender, KeyEventArgs e)
        {
          
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            EnableDisableControls(true);
        }

        private void EnableDisableControls(bool bRet)
        {
            txtMainComplaint.Text = "";
            txtComments.Text = "";
            txtHeadCir.Text = "";
            txtHeight.Text = "";
            txtWeight.Text = "";
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }

            if (m_lstMed.Count > 0)
                m_lstMed.Clear();
            if (m_lstMedGridView.Count > 0)
                m_lstMedGridView.Clear();
            btnNew.IsEnabled = !bRet;
            btnReport.IsEnabled = bRet;
            btnSave.IsEnabled = bRet;
            btnAdd.IsEnabled = bRet;
            txtMainComplaint.IsEnabled = bRet;
            txtComments.IsEnabled = bRet;
            txtHeight.IsEnabled = bRet;     
            txtWeight.IsEnabled = bRet;   
            txtHeadCir.IsEnabled = bRet;      
            autoSuggestionListconrol.autoTextBox.Text = "";
            autoSuggestionListconrol.IsEnabled = bRet;
        }
    }
}
