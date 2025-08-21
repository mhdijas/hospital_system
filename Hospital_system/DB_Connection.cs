using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace Hospital_system
{
    class DB_Connection
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        public string MyConnection()
        {
            string con = @"Data Source=.\SQLExpress;Initial Catalog=Hospital_DB;Integrated Security=True";
            return con;
        }
    }
}
