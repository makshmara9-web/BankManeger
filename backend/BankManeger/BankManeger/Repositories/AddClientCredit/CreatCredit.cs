using BankManeger.Data;
using Microsoft.Data.SqlClient;


public class CreatCredit:IcreatCredit
{
    private readonly DataBase _dataBase;

    public CreatCredit(DataBase dataBase)
    {
        _dataBase = dataBase;
    }

    public async Task<string> ConcretCredit(int id, CreatClientCredit creditdto)
    {
        using var conn = _dataBase.GetConnection();

        await conn.OpenAsync();


        DateTime data = DateTime.Now;

        await using var cmd = new SqlCommand(@"
        DECLARE @InsertedIds TABLE (idCreditConcret INT);

        INSERT dbo.ClientCredits([ClientID] ,[Industry],[CreditAmount]
        ,[RepaidAmount] ,[InterestRate],[DateOfReceipt])

        OUTPUT  INSERTED.idCreditConcret INTO @InsertedIds(idCreditConcret)

        VALUES(@id,@industry,@sum,@repaid,@procent,@date);
        
        SELECT TOP (1) idCreditConcret FROM @InsertedIds;", conn);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@industry", creditdto.targettake);
        cmd.Parameters.AddWithValue("@sum", creditdto.sumcredit);
        cmd.Parameters.AddWithValue("@repaid", 0);
        cmd.Parameters.AddWithValue("@procent", creditdto.procent);
        cmd.Parameters.AddWithValue("@date", data);


        try
        {
            object? rawId = await cmd.ExecuteScalarAsync();
            return rawId is null or DBNull ? "Ошибка при создании кредита": null;
        }
        catch(SqlException ex) when(ex.Number is 547 or 515) { return "Ошибка при создании кредита"; };

    }


}