using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Концентрация
{
    static class BD
    {
        public static SqlConnection conn = new SqlConnection("Data Source = 192.168.166.120\\sqlexpress; " +
            "Initial Catalog = basa32; User ID = basa32; Password = basa32");

        public static void openSQL()
        {
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }
        }


        public static void closeSQL()
        {
            if (conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
}
