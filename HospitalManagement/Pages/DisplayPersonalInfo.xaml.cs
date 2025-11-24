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

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for DisplayPersonalInfo.xaml
    /// </summary>
    public partial class DisplayPersonalInfo : UserControl
    {
        public static readonly RoutedEvent MyMouseLeaveEvent = EventManager.RegisterRoutedEvent("MyMouseLeaveEvent", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DisplayPersonalInfo));
        public event RoutedEventHandler MyMouseLeave
        {
            add { AddHandler(MyMouseLeaveEvent, value); }
            remove { RemoveHandler(MyMouseLeaveEvent, value); }
        }
        ConnectDB myDB = new ConnectDB();
       
        public DisplayPersonalInfo()
        {
            InitializeComponent();
            //UpdatePatentInfo(nRegNo);
        }

        public void UpdatePatentInfo(int nRegNo)
        {      
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(nRegNo);
            txtMobileNo.Content = objPatient.m_mobileNo;
            txtPlace.Content = objPatient.m_Place;
            txtAddress.Text = objPatient.m_Address;
            txtFatherName.Content = objPatient.m_FatherName;
            txtMotherName.Content = objPatient.m_MotherName;
            dtDOB.Content = objPatient.m_DOB.Date.ToString();
        }

        private void UserControl_MouseLeave(object sender, MouseEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(DisplayPersonalInfo.MyMouseLeaveEvent));
        }
    }
}
