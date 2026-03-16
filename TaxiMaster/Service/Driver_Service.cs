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

            return drivers;
        }

        public void Add_Driver(Driver driver)
        {
            Driver_Repos.Add(driver);
        }

        public void Change_Driver()
        {

        }

    }
}
