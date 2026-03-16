using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiMaster.Database
{
    public static class DatabaseConnection
    {

        static string connection_string = "Data Source=DESKTOP-B4BOVIR\\SQLEXPRESS;Initial Catalog=TaxiMaster_New;Integrated Security=True;Trust Server Certificate=True";

        static SqlConnection connect = new SqlConnection(connection_string);

        static public SqlConnection GetConnect()
        {

            if (connect == null)
            {
                connect = new SqlConnection(connection_string);
            }

            return connect;
        }

        public static void OpenConnect()
        {
            if (GetConnect().State == System.Data.ConnectionState.Closed)
            {
                GetConnect().Open();
            } 
        }

        public static void CloseConnect()
        {
            if (GetConnect().State == System.Data.ConnectionState.Open)
            {
                GetConnect().Close();
            }
        }

    }

}
