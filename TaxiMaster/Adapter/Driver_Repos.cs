using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiMaster.Database;
using TaxiMaster.Models;

namespace TaxiMaster.Adapter
{
    public static class Driver_Repos
    {
        static SqlDataAdapter dataAdapter = new SqlDataAdapter("", DatabaseConnection.GetConnect())
        {
            InsertCommand = new SqlCommand("INSERT INTO Водители " +
                "(NameDriver, DateOfBirth, LicenseNumber, LicenseExpiryDate, Address, PhoneNumber, Email) " +
                "VALUES (@NameDriver, @DateOfBirth, @LicenseNumber, @LicenseExpiryDate, @Address, @PhoneNumber, @Email)"),
            UpdateCommand = new SqlCommand(),
            SelectCommand = new SqlCommand(),
        };

        static public void Add(Driver driver)
        {
            dataAdapter.InsertCommand.Parameters.Clear();
            dataAdapter.InsertCommand.Parameters.AddWithValue("@NameDriver", driver.FIO);
            dataAdapter.InsertCommand.Parameters.AddWithValue("@DateOfBirth", driver.DOB);
            dataAdapter.InsertCommand.Parameters.AddWithValue("@LicenseNumber", driver.LicenseNum);
            dataAdapter.InsertCommand.Parameters.AddWithValue("@LicenseExpiryDate", driver.LicenseED);
            dataAdapter.InsertCommand.Parameters.AddWithValue("@Address", driver.Adress);
            dataAdapter.InsertCommand.Parameters.AddWithValue("@PhoneNumber", driver.PhoneNum);
            dataAdapter.InsertCommand.Parameters.AddWithValue("@Email", driver.Email);
            dataAdapter.InsertCommand.ExecuteNonQuery();
        }

    }
}
