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

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for MainPageHeaderLabel.xaml
    /// </summary>
    public partial class MainPageHeaderLabel : Page
    {
        public string m_strHeader = string.Empty;
        public MainPageHeaderLabel(string strHeader)
        {
            m_strHeader = strHeader;
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lblHeaderMsg.Content = m_strHeader;
        }
    }
}
