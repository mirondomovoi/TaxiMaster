using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiMaster.Adapter;
using TaxiMaster.Models;

namespace TaxiMaster.Service
{
    public class Driver_Service
    {
        List<Driver> drivers = new List<Driver>();

        public List<Driver> GetAll()
        {
            var table = Driver_Repos.Select();
            drivers.Clear();

            for (int i = 0; i < table.Rows.Count; i++)
            {
                var row = table.Rows[i];

                Driver driver = new Driver()
                {
                    Driver_ID = Convert.ToInt32(row.ItemArray[0]),
                    FIO = row.ItemArray[1].ToString(),
                    DOB = Convert.ToDateTime(row.ItemArray[2]).Date,
                    LicenseNum = row.ItemArray[3].ToString(),
                    LicenseED = Convert.ToDateTime(row.ItemArray[4]).Date,
                    Adress = row.ItemArray[5].ToString(),
                    PhoneNum = row.ItemArray[6].ToString(),
                    Email = row.ItemArray[7].ToString(),
                    Percent = Convert.ToDecimal(row.ItemArray[8])
                };

                drivers.Add(driver);
            }

            return drivers;
        }

        public void Add_Driver(Driver driver)
        {
            Driver_Repos.Add(driver);
        }

        public void Update_Driver(Driver driver)
        {
            Driver_Repos.Update(driver);
        }

    }
}
