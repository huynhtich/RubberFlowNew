using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace RflCrud.Data
{
    public static class SqlConnectionFactory
    {
        public static IDbConnection Create()
        {
            var cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            var conn = new SqlConnection(cs);
            conn.Open();
            return conn;
        }
    }
}
