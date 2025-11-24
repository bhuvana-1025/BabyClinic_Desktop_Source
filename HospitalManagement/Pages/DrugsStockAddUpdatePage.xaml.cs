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
    /// Interaction logic for DrugsStockAddUpdatePage.xaml
    /// </summary>
    public partial class DrugsStockAddUpdatePage : Page
    {
        ConnectDB myDB = new ConnectDB();
        List<MasterDrugsItemGridView> m_lstDrugsItem = new List<MasterDrugsItemGridView>();
        bool bInit = false;
        int m_selectedItemId = 0;
        List<MasterDrugsItemGridView> m_lstDrugsItemUpdate = new List<MasterDrugsItemGridView>();
        public DrugsStockAddUpdatePage()
        {
            InitializeComponent();
        }


        private void GetDrugsItem()
        {
            if (m_lstDrugsItem.Count > 0)
                m_lstDrugsItem.Clear();
            DataTable dt = myDB.GetAllDrugsItem();
            if (dt.Rows.Count > 0)
            {
                ObservableCollection<MasterDrugsItemGridView> collectionItem = new ObservableCollection<MasterDrugsItemGridView>();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    MasterDrugsItemGridView obj = new MasterDrugsItemGridView();
                    obj.SerialNo = i + 1;
                    obj.DrugName = dt.Rows[i]["DrugName"].ToString();
                    obj.DrugId = int.Parse(dt.Rows[i]["DrugId"].ToString());
                    obj.Rate = decimal.Parse(dt.Rows[i]["Rate"].ToString());
                    obj.TotalStock = int.Parse(dt.Rows[i]["TotalStock"].ToString());
                    if (dt.Rows[i]["ItemDate"] != DBNull.Value)
                        obj.ItemDate = Convert.ToDateTime(dt.Rows[i]["ItemDate"].ToString());
                    else
                        obj.ItemDate = DateTime.Now.Date;
                    m_lstDrugsItem.Add(obj);
                }

            }//dt row checking
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            GetDrugsItem();
            LoadDataGridUpdate();
            ResetUpdate();
        }

        private void txtRate_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+.");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void txtStock_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
       
       


        /// <summary>
        /// Update Tab
        /// </summary>
        private void ResetUpdate()
        {
            datagridUpdate.SelectedIndex = -1;
            m_selectedItemId = 0;
            txtItemNameUpdate.Text = "";
            txtRateUpdate.Text = "";
            txtAvailable.Text = "";
            txtOldStock.Text = "";
            txtNewStock.Text = "";
            
            txtNewButton.Text = "New";
            txtItemNameUpdate.IsEnabled = false;
            txtNewStock.IsEnabled = false;
            txtAvailable.IsEnabled = false;
            txtOldStock.IsEnabled = false;
            txtRateUpdate.IsEnabled = false;
            btnAdd.IsEnabled = true;
            btnUpdate.IsEnabled = false;
        }

        private void ResetControls(bool bVal)
        {
            txtItemNameUpdate.Text = "";
            txtRateUpdate.Text = "";
            txtAvailable.Text = "";
            txtOldStock.Text = "";
            txtNewStock.Text = "";

            txtNewButton.Text = "New";
            txtItemNameUpdate.IsEnabled = bVal;
            txtNewStock.IsEnabled = bVal;
            txtAvailable.IsEnabled = bVal;
            txtOldStock.IsEnabled = bVal;
            txtRateUpdate.IsEnabled = bVal;
        }

        private void LoadDataGridUpdate()
        {
            if (datagridUpdate.Items.Count > 0)
            {
                datagridUpdate.ItemsSource = null;
                datagridUpdate.Items.Clear();
                datagridUpdate.Items.Refresh();
            }
            DataTable dt = myDB.GetAllDrugsItem();
            if (dt.Rows.Count > 0)
            {
                ObservableCollection<MasterDrugsItemGridView> collectionItem = new ObservableCollection<MasterDrugsItemGridView>();
                DateTime dtItemDate = DateTime.Now.Date;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["ItemDate"] != DBNull.Value)
                        dtItemDate = Convert.ToDateTime(dt.Rows[i]["ItemDate"].ToString());
                    else
                        dtItemDate = DateTime.Now.Date;
                    collectionItem.Add(new MasterDrugsItemGridView()
                    {
                        SerialNo = i + 1,
                        DrugName = dt.Rows[i]["DrugName"].ToString(),
                        DrugId = int.Parse(dt.Rows[i]["DrugId"].ToString()),
                        Rate = decimal.Parse(dt.Rows[i]["Rate"].ToString()),
                        TotalStock = int.Parse(dt.Rows[i]["TotalStock"].ToString()),
                        SoldStock = int.Parse(dt.Rows[i]["SoldStock"].ToString()),
                        AvailableStock = int.Parse(dt.Rows[i]["AvailableStock"].ToString()),
                        ItemDate = dtItemDate,
                    });
                }
                this.datagridUpdate.ItemsSource = collectionItem;
                datagridUpdate.Items.Refresh();
                m_selectedItemId = 0;
            }//dt row checking
        }
        private void btnResetUpdate_Click(object sender, RoutedEventArgs e)
        {
            ResetUpdate();
        }

        private void txtRateUpdate_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void txtRateUpdate_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtNewStock_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+-");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void RemoveItem(object sender, RoutedEventArgs e)
        {
            MasterDrugsItemGridView selectedItem = ((FrameworkElement)sender).DataContext as MasterDrugsItemGridView;

            if (selectedItem != null)
            {
                if (MessageBox.Show("Do you want to remove the selected Drugs?", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.OK)
                {
                    if (myDB.DeleteDrugItem(selectedItem.DrugId))
                    {
                        MessageBox.Show("Deleted Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadDataGridUpdate();
                        ResetUpdate();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Failed to Delete", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
            }
        }

        private void UpdateItem(object sender, RoutedEventArgs e)
        {
            MasterDrugsItemGridView selectedItem = ((FrameworkElement)sender).DataContext as MasterDrugsItemGridView;
            if (selectedItem != null)
            {
                ResetControls(true);
                btnAdd.IsEnabled = false;
                btnUpdate.IsEnabled = true;
                m_selectedItemId = selectedItem.DrugId;
                txtItemNameUpdate.Text = selectedItem.DrugName;
                txtRateUpdate.Text = selectedItem.Rate.ToString();
                txtOldStock.Text = selectedItem.TotalStock.ToString();
                txtAvailable.Text = selectedItem.AvailableStock.ToString();
                datagridUpdate.Items.Refresh();
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (txtItemNameUpdate.Text == "")
            {
                MessageBox.Show("Enter the Item Name", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (txtRateUpdate.Text == "")
            {
                MessageBox.Show("Enter the Rate value of the Item", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (txtNewStock.Text == "")
            {
                MessageBox.Show("Enter the Stock Quantity of the Item", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (Regex.IsMatch(txtNewStock.Text, @"[a-zA-Z]"))
            {
                MessageBox.Show("Invalid entry in Newstock.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return ;
            }

            if (m_selectedItemId == 0 || datagridUpdate.SelectedIndex == -1)
            {
                MessageBox.Show("Select the valid Item", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (myDB.CheckAlreadDrugsyItemExistForUpdate(txtItemNameUpdate.Text, m_selectedItemId))
            {
                MessageBox.Show("Drugs  already Added.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MasterDrugsItem obj = new MasterDrugsItem();
            obj.DrugId = m_selectedItemId;
            obj.DrugName = txtItemNameUpdate.Text;
            obj.Rate = decimal.Parse(txtRateUpdate.Text);
            obj.TotalStock = int.Parse(txtOldStock.Text) + int.Parse(txtNewStock.Text);
            obj.AvailableStock = int.Parse(txtNewStock.Text) + int.Parse(txtAvailable.Text);
            obj.ItemDate = Convert.ToDateTime(DateTime.Today.Date);
            if (myDB.UpdateDrugsItem(obj))
            {
                MessageBox.Show("Updated Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                LoadDataGridUpdate();
                ResetUpdate();
                return;
            }
            else
            {
                MessageBox.Show("Failed to Update", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

     

        private bool AddDrug()
        {

            if (txtItemNameUpdate.Text == "")
            {
                MessageBox.Show("Enter the Drug Name", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            if (txtRateUpdate.Text == "")
            {
                MessageBox.Show("Enter the Rate value of the Item", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            if (txtNewStock.Text == "")
            {
                MessageBox.Show("Enter the Stock Quantity of the Item", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }

            if (Regex.IsMatch(txtNewStock.Text, @"[a-zA-Z]"))
            {
                MessageBox.Show("Invalid entry in Newstock.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (myDB.CheckAlreadDrugItemExist(txtItemNameUpdate.Text))
            {
                MessageBox.Show("Drugs  already Added.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

           
            MasterDrugsItem obj = new MasterDrugsItem();
            obj.DrugName = txtItemNameUpdate.Text;
            obj.Rate = decimal.Parse(txtRateUpdate.Text);
            if (txtNewStock.Text == "")
                obj.TotalStock = 0;
            else
                obj.TotalStock = int.Parse(txtNewStock.Text);
            obj.SoldStock = 0;
            obj.AvailableStock = obj.TotalStock;
            obj.ItemDate = Convert.ToDateTime(DateTime.Today.Date);
            if (myDB.AddDrugsItem(obj))
            {
                MessageBox.Show("Added Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                LoadDataGridUpdate();
                ResetUpdate();
                return true;
            }
            else
            {
                MessageBox.Show("Failed to Add", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
       

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtNewButton.Text == "New")
            {
                txtNewButton.Text = "Add";
                txtOldStock.Text = "";
                txtOldStock.IsEnabled = false;
                txtAvailable.Text = "";
                txtAvailable.IsEnabled = false;
                txtItemNameUpdate.IsEnabled = true;
                txtNewStock.IsEnabled = true;
                txtAvailable.IsEnabled = false;
                txtOldStock.IsEnabled = false;
                txtRateUpdate.IsEnabled = true;
            }
            else//Add
            {
                if(AddDrug()== true)
                {
                    txtNewButton.Text = "New";
                    txtOldStock.Text = "";
                    txtOldStock.IsEnabled = true;
                    txtAvailable.Text = "";
                    txtAvailable.IsEnabled = true;
                    txtItemNameUpdate.IsEnabled = false;
                    txtNewStock.IsEnabled = false;
                    txtAvailable.IsEnabled = false;
                    txtOldStock.IsEnabled = false;
                    txtRateUpdate.IsEnabled = false;
                }
                
            }
        }

        private void datagridUpdate_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
