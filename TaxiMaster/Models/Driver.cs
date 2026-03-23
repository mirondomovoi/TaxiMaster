using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiMaster.Models
{
    public class Driver
    {
        public int Driver_ID { get; set; }
        public string FIO { get; set; }
        public DateTime DOB { get; set; }
        public string LicenseNum { get; set; }
        public DateTime LicenseED { get; set; }
        public string Adress {  get; set; }
        public string PhoneNum { get; set; }
        public string Email { get; set; }
        public decimal Percent { get; set; }
    }
}
