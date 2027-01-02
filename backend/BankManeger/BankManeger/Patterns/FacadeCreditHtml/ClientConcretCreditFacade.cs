using BankManeger.Data;
using BankManeger.Models;
using BankManeger.Repositories;
using Microsoft.Data.SqlClient;
namespace BankManeger.Patterns.FacadeCreditHtml
{
    public class ClientConcretCreditFacade : IconcretCredit
    {


        private readonly DataBase _dataBase;

        private ICreditRepository _creditRepository;
        public ClientConcretCreditFacade(DataBase dataBase,ICreditRepository creditRepository)
        {
            _dataBase = dataBase;
            _creditRepository = creditRepository;
        }
        private string SqlSelectSql = "SELECT [idCreditConcret], [Industry],[CreditAmount] ,[RepaidAmount],[InterestRate]" +
            ",[DateOfReceipt]  FROM ClientCredits";

        public async Task<List<ConcretCredit?>> concretcredit(int clientID)
        {

            await using var conn = _dataBase.GetConnection();

            await conn.OpenAsync();

            List<ConcretCredit> list = new List<ConcretCredit>();

            string Sql = $"{SqlSelectSql} WHERE(ClientId = @id)";

            await using var cmd = new SqlCommand(Sql, conn);

            cmd.Parameters.AddWithValue("@id", clientID);

            await using var reader = await cmd.ExecuteReaderAsync();


            while (await reader.ReadAsync())
            {

                list.Add(MapConcretCredit(reader));

            }


            return list; 

        }

        public async Task<CreditSummary?> getClientCreditSummary(int id)
        {

            return await _creditRepository.GetClientDashboardAsync(id);

        }

        private ConcretCredit MapConcretCredit(SqlDataReader reader) => new ConcretCredit()
        {
            IdCredit = reader.GetInt32(0),
            Industry = reader.GetString(1),
            CreditAmount = (float)reader.GetDouble(2),
            RepaidAmount = (float)reader.GetDouble(3),
            InterestRate = (float)reader.GetDouble(4),
            DateOfReceipt = reader.GetDateTime(5),
        };



    }
}
