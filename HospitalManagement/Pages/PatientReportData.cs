using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Pages
{
    public class PatientReportData
    {
        public int RegNo { get; set; }
        public string DateOfConsulting { get; set; }
        public string MainComplaint { get; set; }
        public string SubComplaint { get; set; }
        public string Height { get; set; }
        public string Weight { get; set; }
        public string HC { get; set; }
        public string PatientName { get; set;}
        public string PatientAge { get; set; }
        public string HFA { get; set; }
        public string WFA { get; set; }
        public string HCFA { get; set; }
    }
}
