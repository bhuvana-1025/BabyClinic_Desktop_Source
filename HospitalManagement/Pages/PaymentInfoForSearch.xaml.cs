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
using System.Collections.ObjectModel;

using System.Reflection;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for PaymentInfoForSearch.xaml
    /// </summary>
    public partial class PaymentInfoForSearch : Window
    {
        ConnectDB myDB = new ConnectDB();
        int m_nRegNo = 0;
        string m_strName = string.Empty;
        List<Medicine> m_lstSelectedMed = new List<Medicine>();
        List<MiscellaneousItem> m_lstSelectedMisc = new List<MiscellaneousItem>();
        List<PatientMedicineInfo> m_lstSelectedPatientMedicalInfo = new List<PatientMedicineInfo>();
        DateTime selectedDate = DateTime.Today.Date;
        int nSelectedCaseId = 0;
        int nMainGridCurrSelectedIndex = -1;
        public PaymentInfoForSearch(int nRegNo, string strName)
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
                int nTotal = 0;
                DateTime ConsultationDate = DateTime.Now.Date;
                if (DBNull.Value.Equals(dt.Rows[i]["ConsultDate"]))
                    ConsultationDate = DateTime.MinValue;
                else
                    ConsultationDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString());

                if (dt.Rows[i]["Medicine"] != DBNull.Value)
                {
                    byte[] val = (byte[])dt.Rows[i]["Medicine"];
                    medList = myDB.DeserializeList<Medicine>(val);
                    if (medList != null)
                        nTotal = GetTotalValue(medList);
                    else
                        nTotal = 0;
                }
                var item = new PatientPaymentInfo
                {
                    SerialNo = i + 1,
                    PaymentDate = Convert.ToDateTime(dt.Rows[i]["PaidDate"].ToString()),
                    ConsultationDate = Convert.ToDateTime(dt.Rows[i]["ConsultDate"].ToString()),
                    CaseId= int.Parse(dt.Rows[i]["CaseId"].ToString()),
                    PaidAmount = int.Parse(dt.Rows[i]["PaidAmount"].ToString()),
                    BalanceAmount = int.Parse(dt.Rows[i]["BalanceAmount"].ToString()),
                    TotalAmount = int.Parse(dt.Rows[i]["TotalAmount"].ToString()),
                    Status = dt.Rows[i]["PaidStatus"].ToString(),
                    PaymentId = int.Parse(dt.Rows[i]["Id"].ToString())
                  
                };
                list[i] = item;
            }
            this.DataContext = list;
            grd.SelectedIndex = nMainGridCurrSelectedIndex;
        }

        private int GetTotalValue(List<Medicine> lstMed)
        {
            int ntotal = 0;
            for (int i = 0; i < lstMed.Count; i++)
            {
                if (lstMed[i].bConcession != true)
                    ntotal = ntotal + lstMed[i].Rate;
            }
            return ntotal;
        }
        private void GetFeesDetails(int PaymentId)
        {
            DataTable dt = myDB.GetPaymentInfoFromPaymentId(m_nRegNo, PaymentId);
            m_lstSelectedMed = new List<Medicine>();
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
                nTotal = nTotal + lstMedicine[i].Rate;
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
                    bBill = lstMiscItem[i].bBill,
                    bRejectByPatient=false,
                    bConcessionStatus = lstMiscItem[i].bConcession,
                    bMiscItems = true,
                    bAddedByNurse=false
                });
                nTotal = nTotal + lstMiscItem[i].Rate;
            }
            dataGridMed.ItemsSource = collectionMedicine;
            dataGridMed.Items.Refresh();
        }

        private void grd_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grd.SelectedIndex > -1)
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
                lblTotal.Content = obj.TotalAmount.ToString();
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
                LoadDataGrid(m_lstSelectedMed, m_lstSelectedMisc);
            }
        }
        private int CalcualteRate(int nQuantity, string strMedicineName)
        {
            int nRate = 0;
            nRate = myDB.GetRateForDrugs(strMedicineName) * nQuantity;
            return nRate;
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Do you want to Save the changes?", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
            {
                byte[] data = myDB.SerializeList<Medicine>(m_lstSelectedMed);
                PatientPaymentInfo obj = grd.SelectedItem as PatientPaymentInfo;
                int nNewTotal = 0;
                int nBalanceAmount = 0;

                string strPaidStatus = myDB.GetPaidStatus(obj.PaymentId, m_nRegNo);
                nNewTotal = int.Parse(lblTotal.Content.ToString());
                if (strPaidStatus == "NP")
                {
                    if (nNewTotal == 0)
                        strPaidStatus = "Paid";
                    if (myDB.UpdatePaymentForCaseHistory1(m_nRegNo, obj.PaymentId, data, nNewTotal, strPaidStatus))
                    {
                        MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        SetDataGrid();
                    }

                    else
                        MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    nBalanceAmount = nNewTotal - obj.PaidAmount;
                    if (nBalanceAmount == 0)
                        strPaidStatus = "Paid";
                    if (myDB.UpdateMedicineToCaseHistoryAndPayment(m_nRegNo, nSelectedCaseId, data,data, nNewTotal, nBalanceAmount, strPaidStatus, obj.PaymentId))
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
                lblTotal.Content = nPrevTotal - m_lstSelectedMed[currentRowIndex].Rate;
                m_lstSelectedMed[currentRowIndex].bConcession = true;
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void grd_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}


