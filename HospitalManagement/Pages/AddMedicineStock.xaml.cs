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
    /// Interaction logic for AddMedicineStock.xaml
    /// </summary>
    public partial class AddMedicineStock : Page
    {
        ConnectDB myDB = new ConnectDB();
        List<MasterDrugsItemGridView> m_lstDrugsItem = new List<MasterDrugsItemGridView>();
        bool bInit = false;
        public AddMedicineStock()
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
                    obj.TotalStock = int.Parse(dt.Rows[i]["TotalStock"].ToString());
                    obj.SoldStock = int.Parse(dt.Rows[i]["SoldStock"].ToString());
                    obj.AvailableStock = int.Parse(dt.Rows[i]["AvailableStock"].ToString());
                    m_lstDrugsItem.Add(obj);
                }

            }//dt row checking
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            GetDrugsItem();
            LoadDataGrid();
        }
        private void SetDataGrid(MasterDrugsItem objNew)
        {
            MasterDrugsItemGridView bObj = new MasterDrugsItemGridView();
            bObj.SerialNo = m_lstDrugsItem.Count + 1;
            bObj.DrugName = objNew.DrugName;
            bObj.Rate = objNew.Rate;
            bObj.TotalStock = objNew.TotalStock;
            bObj.AvailableStock = objNew.AvailableStock;
            bObj.SoldStock = objNew.SoldStock;
            bObj.ItemDate = objNew.ItemDate;
            bObj.DrugId = objNew.DrugId;
            m_lstDrugsItem.Add(bObj);
            LoadDataGrid();
        }

        private void LoadDataGrid()
        {
            bInit = true;
            if (datagrid.Items.Count > 0)
            {
                datagrid.ItemsSource = null;
                datagrid.Items.Clear();
                datagrid.Items.Refresh();
            }
            this.datagrid.ItemsSource = m_lstDrugsItem;
            datagrid.Items.Refresh();
            bInit = false;
        }

        private void Reset()
        {
            txtItemName.Text = "";
            txtRate.Text = "";
            txtStock.Text = "";
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtItemName.Text == "")
            {
                MessageBox.Show("Enter the Drugs Name", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (txtRate.Text == "")
            {
                MessageBox.Show("Enter the Rate value of the Drugs", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (myDB.CheckAlreadDrugItemExist(txtItemName.Text))
            {
                MessageBox.Show("Drugs  already created.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MasterDrugsItem obj = new MasterDrugsItem();
            obj.DrugName = txtItemName.Text;
            obj.Rate = decimal.Parse(txtRate.Text);
            if (txtStock.Text == "")
                obj.TotalStock = 0;
            else
                obj.TotalStock = int.Parse(txtStock.Text);
            obj.SoldStock = 0;
            obj.AvailableStock = obj.TotalStock;
            obj.ItemDate = Convert.ToDateTime(DateTime.Today.Date);
            if (myDB.AddDrugsItem(obj))
            {
                // MessageBox.Show("Added Successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                SetDataGrid(obj);
                Reset();
                return;
            }
            else
            {
                MessageBox.Show("Failed to Add", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            Reset();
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

        private void datagrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
    }
}
