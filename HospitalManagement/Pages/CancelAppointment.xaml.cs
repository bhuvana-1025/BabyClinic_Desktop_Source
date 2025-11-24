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
using System.Net;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for CancelAppointment.xaml
    /// </summary>
    public class CancelAppointmentHistory
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public DateTime dtDOB { get; set; }
        public DateTime dtDOA { get; set; }
        public string Name { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
    }
    public partial class CancelAppointment : Window
    {
        ConnectDB myDB = new ConnectDB();
        public CancelAppointment()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateGrid();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void CreateColumns()
        {
            Style s = new Style();
            s.Setters.Add(new Setter(TextBox.TextAlignmentProperty, TextAlignment.Center));
            for (int i = 0; i < 8; i++)
            {
                DataGridTextColumn dataGridTextColumn = new DataGridTextColumn();
                if (i == 0)
                {
                    dataGridTextColumn.Header = "SL.No";
                    dataGridTextColumn.Width = 50;
                    dataGridTextColumn.Binding = new Binding("SerialNo");
                    dataGridTextColumn.IsReadOnly = true;
                    dataGridTextColumn.CellStyle = s;
                    dataGrid.Columns.Add(dataGridTextColumn);
                }
                else if (i == 1)
                {
                    dataGridTextColumn.Header = "Date Of Appointment";
                    dataGridTextColumn.Width = 90;
                    dataGridTextColumn.Binding = new Binding("dtDOA");
                    dataGridTextColumn.IsReadOnly = true;
                    dataGridTextColumn.CellStyle = s;
                    dataGrid.Columns.Add(dataGridTextColumn);
                }
                else if (i == 2)
                {
                    dataGridTextColumn.Header = "Booking Date";
                    dataGridTextColumn.Width = 90;
                    dataGridTextColumn.Binding = new Binding("dtDOB");
                    dataGridTextColumn.IsReadOnly = true;
                    dataGridTextColumn.CellStyle = s;
                    dataGrid.Columns.Add(dataGridTextColumn);
                }
                else if (i == 3)
                {
                    dataGridTextColumn.Header = "Register No";
                    dataGridTextColumn.Width = 60;
                    dataGridTextColumn.Binding = new Binding("RegNo");
                    dataGridTextColumn.IsReadOnly = true;
                    dataGridTextColumn.CellStyle = s;
                    dataGrid.Columns.Add(dataGridTextColumn);
                }
                else if (i == 4)
                {
                    dataGridTextColumn.Header = "Name";
                    //dataGridTextColumn.Width = 50;
                    dataGridTextColumn.Binding = new Binding("Name");
                    dataGridTextColumn.IsReadOnly = true;
                    dataGridTextColumn.CellStyle = s;
                    dataGrid.Columns.Add(dataGridTextColumn);
                }
                else if (i == 5)
                {
                    dataGridTextColumn.Header = "TimeSlot";
                    dataGridTextColumn.Width = 70;
                    dataGridTextColumn.Binding = new Binding("TimeSlot");
                    dataGridTextColumn.IsReadOnly = true;
                    dataGridTextColumn.CellStyle = s;
                    dataGrid.Columns.Add(dataGridTextColumn);
                }
              
                else if (i == 6)
                {
                    DataGridTemplateColumn gvc = new DataGridTemplateColumn();
                    gvc.Width = 35;
                    gvc.Header = "Status";
                    gvc.CellStyle = s;
                    //set up the stack panel
                    FrameworkElementFactory spFactory = new FrameworkElementFactory(typeof(StackPanel));
                    spFactory.Name = "myComboFactory";
                    spFactory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);

                    var buttonTemplate = new FrameworkElementFactory(typeof(Button));
                    var text = new FrameworkElementFactory(typeof(Image));
                    text.SetValue(Image.SourceProperty, new BitmapImage(new Uri("pack://application:,,,/Images/cancel.png")));
                    buttonTemplate.SetValue(Button.HeightProperty, 30.0);
                    buttonTemplate.SetValue(Button.WidthProperty, 30.0);
                    buttonTemplate.SetValue(Button.ToolTipProperty, "Cancel");
                    buttonTemplate.SetValue(Button.CursorProperty, Cursors.Hand);
                    buttonTemplate.AppendChild(text);
                    buttonTemplate.AddHandler(Button.ClickEvent, new RoutedEventHandler(Button_Filter_Click));
                    spFactory.AppendChild(buttonTemplate);

                    DataTemplate dataTemplate = new DataTemplate() { VisualTree = spFactory };
                    gvc.CellTemplate = dataTemplate;
                    dataGrid.Columns.Add(gvc);
                }

            }
        }
        private void Button_Filter_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult ret = MessageBox.Show("Do you want to cancel the selected Appointment", GlobalVariables.MsgCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (ret == MessageBoxResult.Cancel)
                return;
            int regNo = int.Parse(((CancelAppointmentHistory)dataGrid.SelectedItem).RegNo.ToString());
            DateTime dt = Convert.ToDateTime(((CancelAppointmentHistory)dataGrid.SelectedItem).dtDOA.ToString());
            if(myDB.CancelAppointment(regNo,dt))
            {
                MessageBox.Show("Appointment Deleted", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                dataGrid.ItemsSource = null;
                if (dataGrid.Columns.Count > 0)
                    dataGrid.Columns.Clear();
                dataGrid.Items.Refresh();
                UpdateGrid();
            }
            
        }

        private void UpdateGrid()
        {
            CreateColumns();
            DataTable dt = myDB.GetAppointmentHistoryForCancel();
            List<CancelAppointmentHistory> lstApp = new List<CancelAppointmentHistory>();

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    var temp = new CancelAppointmentHistory()
                    {
                        SerialNo = i + 1,
                        RegNo = int.Parse(dt.Rows[i]["RegNo"].ToString()),
                        Name = dt.Rows[i]["Name"].ToString(),
                        dtDOA = (Convert.ToDateTime(dt.Rows[i]["DOA"].ToString())).Date,
                        dtDOB = (Convert.ToDateTime(dt.Rows[i]["DOB"].ToString())).Date,
                        TimeSlot = dt.Rows[i]["TimeSlot"].ToString()
                    };

                    lstApp.Add(temp);
                }
                dataGrid.ItemsSource = lstApp;
            }
        }


    }
}
