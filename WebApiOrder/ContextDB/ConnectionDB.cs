using Microsoft.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;

namespace WebApiOrder.ContextDB
{
    public class ConnectionDB
    {
        private readonly string _connectionString;
        public ConnectionDB(string connectionString) {
            _connectionString = connectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
