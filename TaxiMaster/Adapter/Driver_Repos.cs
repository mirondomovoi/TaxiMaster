using System;
using System.Collections.Generic;
using System.Data;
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
                "VALUES (@NameDriver, @DateOfBirth, @LicenseNumber, @LicenseExpiryDate, @Address, @PhoneNumber, @Email)", DatabaseConnection.GetConnect()),
            UpdateCommand = new SqlCommand("UPDATE drivers SET NameDriver = @NameDriver, DateOfBirth = @DateOfBirth," +
                                           "LicenseNumber = @LicenseNumber, LicenseExpiryDate = @LicenseExpiryDate, Address = @Address," +
                                           "PhoneNumber = @PhoneNumber, Email = @Email " +
                                           "WHERE DriverID = @DriverID", DatabaseConnection.GetConnect()),
            SelectCommand = new SqlCommand(@"SELECT Водители.DriverID
                                            ,[NameDriver]
                                            ,[DateOfBirth]
                                            ,[LicenseNumber]
                                            ,[LicenseExpiryDate]
                                            ,[Address]
                                            ,[PhoneNumber]
                                            ,[Email]
	                                        ,(convert(float(2), (SELECT COUNT(*) FROM Штрафы where Штрафы.DriverID = Водители.DriverID)) 
	                                        / (convert(float(2), (SELECT COUNT(*) FROM Поездки where Поездки.DriverID = Водители.DriverID))) * 100) AS [Коэффициент (%)]
                                        FROM Водители", DatabaseConnection.GetConnect()),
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

        static public void Update(Driver driver)
        {
            dataAdapter.UpdateCommand.Parameters.Clear();
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@NameDriver", driver.FIO);
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@DateOfBirth", driver.DOB.ToString("dd.MM.yyyy"));
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@LicenseNumber", driver.LicenseNum);
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@LicenseExpiryDate", driver.LicenseED.ToString("dd.MM.yyyy"));
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@Address", driver.Adress);
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@PhoneNumber", driver.PhoneNum);
            dataAdapter.UpdateCommand.Parameters.AddWithValue("@Email", driver.Email);
            dataAdapter.UpdateCommand.ExecuteNonQuery();
        }

        private static DataSet data = new DataSet();

        static public DataTable Select()
        {
            data.Clear();
            dataAdapter.Fill(data);

            return data.Tables[0];
        }

    }
}
