using BankManeger.Data;
using BankManeger.Models;
using Microsoft.Data.SqlClient;

namespace BankManeger.Repositories
{
    public class CreditPersonRepository : ICreditPersonRepository
    {
        private readonly DataBase _dataBase;

        public CreditPersonRepository(DataBase dataBase) => _dataBase = dataBase;

        private string SqlSelectSql = "SELECT [idCreditConcret], [Industry],[CreditAmount] ,[RepaidAmount],[InterestRate]" +
            ",[DateOfReceipt]  FROM ClientCredits";

        private async Task<ClientDashboardDto?> GetClientId(int clientID)
        {
           await using var conn =  _dataBase.GetConnection();
            
           await conn.OpenAsync();

            string Sql = $"{SqlSelectSql} WHERE(ClientId = @id)";

            await using var cmd = new SqlCommand(Sql,conn);

            cmd.Parameters.AddWithValue("@id", clientID);

            await using var reader = await cmd.ExecuteReaderAsync();


            return await reader.ReadAsync() ? Map(reader) : null;
        }
        public Task<ClientDashboardDto?> GetConcretCreditPerson(int clienId)
        {
            return GetClientId(clienId);
        }

        private  ClientDashboardDto Map(SqlDataReader reader) => new ClientDashboardDto()
        {
            IdCredit = reader.GetInt32(0),
            Industry = reader.GetString(1),
            CreditAmount = reader.GetDouble(2),
            RepaidAmount = reader.GetDouble(3),
            InterestRate = reader.GetDouble(4),
            DateOfReceipt = reader.GetDateTime(5),
        };


    }
}
