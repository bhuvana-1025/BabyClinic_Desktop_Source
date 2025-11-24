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
    /// Interaction logic for AddNewMedicine.xaml
    /// </summary>
    public partial class AddNewMedicine : Window
    {
        ConnectDB myDB = new ConnectDB();
        List<string> lstDrugs = new List<string>();
        List<Medicine> m_lstMed = new List<Medicine>();
        List<MedicineGridView> m_lstMedGridView = new List<MedicineGridView>();
        List<MedicineGridView> m_lstMedGridViewPrev = new List<MedicineGridView>();
        bool bInit = false;
        public AddNewMedicine()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < GlobalVariables.m_lstGlobalMedicine.Count; i++)
            {
                m_lstMed.Add(GlobalVariables.m_lstGlobalMedicine[i]);
            }
            m_lstMedGridView = ConvertMedicineToGridView(m_lstMed);
            m_lstMedGridViewPrev= ConvertMedicineToGridView(m_lstMed);
            LoadDataGrid(m_lstMedGridView);
            LoadDrugs();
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


        private void LoadDataGrid(List<MedicineGridView> lstMedGridView)
        {
            bInit = true;
            if (dataGridMed.Items.Count > 0)
            {
                dataGridMed.ItemsSource = null;
                dataGridMed.Items.Clear();
                dataGridMed.Items.Refresh();
            }
            this.dataGridMed.ItemsSource = lstMedGridView;
            dataGridMed.Items.Refresh();
            bInit = false;
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (GlobalVariables.m_lstGlobalMedicine.Count > 0)
            {
                GlobalVariables.m_lstGlobalMedicine.Clear();
            }
            for (int i=0;i<m_lstMed.Count;i++)
            {
                GlobalVariables.m_lstGlobalMedicine.Add(m_lstMed[i]);
            }
            UpdateStockList();
            DialogResult = true;
            this.Close();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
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
        }

        private int CalcualteRate(int nQuantity, string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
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
                int currIndex = m_lstMed.FindIndex(x => x.MedicineName == bObj.MedicineName);
                if (currIndex != -1)
                {
                    if (m_lstMed[currIndex].bConcession != true)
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
            bObjView.bPrescription=false;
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
            LoadDataGrid(m_lstMedGridView);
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
                    m_lstMedGridView[currentRowIndex].Rate = CalcualteRate(int.Parse(selectedVal.Text), m_lstMedGridView[currentRowIndex].MedicineName);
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

                    MedicineGridView bView = m_lstMedGridView[i];
                    bView.SlNo = i + 1;
                }
                LoadDataGrid(m_lstMedGridView);
            }
        }

        private void autoSuggestionListconrol_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }

        private List<MedicineGridView> ConvertMedicineToGridView(List<Medicine> lstInputMed)
        {
            List<MedicineGridView> lstOutput = new List<MedicineGridView>();
            for (int i = 0; i < lstInputMed.Count; i++)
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
                bObjView.AvailableStock = myDB.GetDrugsAvailableStockList(bObjView.DrugId);
                bObjView.SoldStock = myDB.GetDrugsSoldStockList(bObjView.DrugId);
                bObjView.TotalStock = myDB.GetDrugsTotalStockList(bObjView.DrugId);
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
    }
}
