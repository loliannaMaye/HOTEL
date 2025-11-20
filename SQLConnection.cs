using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HotelRS
{
    internal class SQLConnection
    {
        public static class SQLConnections
        {

            private static readonly string connectionString =
            "Data Source=BUCHIRO\\SQLEXPRESS;Initial Catalog = HotelResDB; Integrated Security = True";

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
}
