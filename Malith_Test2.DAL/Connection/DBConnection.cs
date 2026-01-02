using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Malith_Test2.DAL.Connection
{
    public class DBConnection
    {
        private static string connectionString;

        static DBConnection()
        {

            connectionString = ConfigurationManager.ConnectionStrings["Test2_Malith"].ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static string GetConnectionString()
        {
            return connectionString;
        }

    }
}
