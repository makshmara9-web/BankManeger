using Microsoft.Data.SqlClient;

namespace BankManeger.Data
{
    public class DataBase
    {
        private readonly string _connectionString;
        public DataBase(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
