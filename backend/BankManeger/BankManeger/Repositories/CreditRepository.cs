using BankManeger.Data;
using BankManeger.Models;
using Microsoft.Data.SqlClient;
using System.IO.Pipelines;

namespace BankManeger.Repositories
{
    public class CreditRepository : ICreditRepository
    {
        private readonly DataBase _dataBase;

        public CreditRepository(DataBase dataBase) => _dataBase = dataBase;

        private const string SelectSql =
               @"SELECT TotalCreditCount, TotalRepaidCreditCount,
                     OverduePaymentCount, RemainingDebt,NearestPaymentDate,TotalCreditAmount
              FROM dbo.ClientFinancials";

        private async Task<CreditSummary?> GetIdAsync(int id) {

            await using var conn = _dataBase.GetConnection();

            await conn.OpenAsync();

            string Sql = $"{SelectSql} WHERE(ClientId  = @id)";

            await using var cmd = new SqlCommand(Sql, conn);

            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();

            return await reader.ReadAsync() ? Map(reader) : null;

        }

        public Task<CreditSummary?> GetClientDashboardAsync(int clienId)
        {
            return GetIdAsync(clienId);
        }

        private CreditSummary Map(SqlDataReader reader) => new()
        {
            ActiveCredits = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
            TotalRepaidCreditCount = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1)),
            OverdueCount = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
            TotalDebt = (decimal)(reader.IsDBNull(3) ? 0f : Convert.ToSingle(reader.GetValue(3))),
            NearestPaymentDate = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4),
            TotalCreditAmount = (decimal)(reader.IsDBNull(5) ? 0f : Convert.ToSingle(reader.GetValue(5)))
        };

    }
}
