using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Pages
{
    public class MedicineReportData
    {
        public int SlNo { get; set; }
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Notes { get; set; }
    }
}
