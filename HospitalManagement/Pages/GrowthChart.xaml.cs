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

using System.Windows.Controls.DataVisualization.Charting;

namespace HospitalManagement.Pages
{
    /// <summary>
    /// Interaction logic for GrowthChart.xaml
    /// </summary>
    public partial class GrowthChart : Page
    {
        ConnectDB myDB = new ConnectDB();
        public string m_strName = string.Empty;
        int m_nRegNo = 0;
        public GrowthChart(int nRegNo, string strName)
        {
            m_nRegNo = nRegNo;
            m_strName = strName;
            InitializeComponent();
        }

        private void LoadHeightChartData()
        {
            ((LineSeries)mcHeightChart.Series[0]).ItemsSource = new KeyValuePair<Double, Double>[]{
                new KeyValuePair<Double, Double>(7.3, 13),
                new KeyValuePair<Double, Double>(9.8, 14),
                new KeyValuePair<Double, Double>(10.2, 12),
                new KeyValuePair<Double, Double>(13.5, 15),
                new KeyValuePair<Double, Double>(16.3, 13),
                new KeyValuePair<Double, Double>(17, 14),
                new KeyValuePair<Double, Double>(18.3, 12),
                new KeyValuePair<Double, Double>(19, 15),
                new KeyValuePair<Double, Double>(20.2, 13) };
        }
        private void LoadWeightChartData()
        {
            ((LineSeries)mcWeightChart.Series[0]).ItemsSource = new KeyValuePair<Double, Double>[]{
                new KeyValuePair<Double, Double>(7.3, 13),
                new KeyValuePair<Double, Double>(9.8, 14),
                new KeyValuePair<Double, Double>(10.2, 12),
                new KeyValuePair<Double, Double>(13.5, 15),
                new KeyValuePair<Double, Double>(16.3, 13),
                new KeyValuePair<Double, Double>(17, 14),
                new KeyValuePair<Double, Double>(18.3, 12),
                new KeyValuePair<Double, Double>(19, 15),
                new KeyValuePair<Double, Double>(20.2, 13) };
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadHeightVsAgeData();
            LoadWeightVsAgeData();
            //LoadHeightChartData();
            //LoadWeightChartData();
        }

        private void LoadHeightVsAgeData()
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);   
            DataTable dtHeight = myDB.GetCaseHistoryFromRegNo(m_nRegNo);
            int nArraySize = dtHeight.Rows.Count;
            List<KeyValuePair<Double, Double>> lstObj = new List<KeyValuePair<Double, Double>>();
            if (dtHeight.Rows.Count>0)
            {
                for(int i=0;i< dtHeight.Rows.Count;i++)
                {
                    Age myAge = new Age((DateTime)objPatient.m_DOB.Date,Convert.ToDateTime(dtHeight.Rows[i]["ConsultDate"].ToString()));
                    string strAge = AgeInMonths(myAge);
                    KeyValuePair<Double, Double> val = new KeyValuePair<double, double>(
                    Convert.ToDouble(strAge), Convert.ToDouble(dtHeight.Rows[i]["Height"].ToString()));
                    lstObj.Add(val);
                }
                ((LineSeries)mcHeightChart.Series[0]).ItemsSource = lstObj;
            }
        }

        private void LoadWeightVsAgeData()
        {
            Patient objPatient = new Patient();
            objPatient = myDB.GetPatientInfo(m_nRegNo);
            DataTable dtHeight = myDB.GetCaseHistoryFromRegNo(m_nRegNo);
            int nArraySize = dtHeight.Rows.Count;
            List<KeyValuePair<Double, Double>> lstObj = new List<KeyValuePair<Double, Double>>();
            if (dtHeight.Rows.Count > 0)
            {
                for (int i = 0; i < dtHeight.Rows.Count; i++)
                {
                    Age myAge = new Age((DateTime)objPatient.m_DOB.Date, Convert.ToDateTime(dtHeight.Rows[i]["ConsultDate"].ToString()));
                    string strAge = AgeInMonths(myAge);
                    KeyValuePair<Double, Double> val = new KeyValuePair<double, double>(
                    Convert.ToDouble(strAge), Convert.ToDouble(dtHeight.Rows[i]["Width"].ToString()));
                    lstObj.Add(val);
                }
                ((LineSeries)mcWeightChart.Series[0]).ItemsSource = lstObj;
            }
        }
        private string AgeInMonths(Age val)
        {
            string strAge = string.Empty;
            if(val!=null)
            {
                int nTotalMonths = (val.Years * 12) + val.Months;
                strAge = nTotalMonths + "." + val.Days;
            }
            
            return strAge;
        }
    }
}
