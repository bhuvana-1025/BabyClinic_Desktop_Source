using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Pages
{
    public class BillItemReportDataNew
    {
        public int SlNo { get; set; }
        public string ItemName { get; set; }
        public string Quantity { get; set; }
        public string RatePerItem { get; set; }
        public string Total { get; set; }
        public string NetTotal { get; set; }
    }
}
