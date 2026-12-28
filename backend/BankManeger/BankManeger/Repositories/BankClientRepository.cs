using BankManeger.Models;
using BankManeger.Repositories;
using Microsoft.Data.SqlClient;

namespace BankManeger.Data
{
    public class BankClientRepository : IBankClientRepository
    {

        private readonly DataBase _database;
        public BankClientRepository(DataBase dataBase) => _database = dataBase;

        private const string SelectSql = "SELECT id, FirstName, LastName,Patronymic,HBD,Login FROM dbo.BankClient ";



        public async Task<ClientInfoDto?> GetByIdAsync(int id)
        {
            await using var conn = _database.GetConnection();
            await conn.OpenAsync();
            string sql = $"{SelectSql} WHERE id = @id";
            await using var cmd = new SqlCommand(SelectSql + "WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            return  await reader.ReadAsync() ? Map(reader) : null;
        }

        public async Task<List<ClientInfoDto>> GetAllAsynk()
        {
            var list = new List<ClientInfoDto>();
            using var conn = _database.GetConnection();
            await conn.OpenAsync();

            await using var cmd = new SqlCommand(SelectSql, conn);

            await using var reader  = await cmd.ExecuteReaderAsync();

            while(await reader.ReadAsync()) { list.Add(Map(reader)); }

            return list;

        }

        public async Task<int?> RegisterClientAsync(RegisterRequestsDto req)
        {
            using var conn = _database.GetConnection();
            await conn.OpenAsync();

            await using (var chec = new SqlCommand(@"SELECT * FROM BankClient WHERE(login = @login)",conn))
            {
                chec.Parameters.AddWithValue("@login", req.Login);

                if(await chec.ExecuteScalarAsync() is not null)
                {
                    return null;
                }
            }


            await using var cmd = new SqlCommand(@"
             INSERT INTO dbo.BankClient(FirstName, LastName,Patronymic, HBD, Login, Password)
             VALUES(@first,@last,@patronymic,@hbd,@login,@password)
               SELECT CAST(SCOPE_IDENTITY() AS int);", conn);

            cmd.Parameters.AddWithValue("@first", req.FirstName);
            cmd.Parameters.AddWithValue("@last", req.LastName);
            cmd.Parameters.AddWithValue("@patronymic", req.Patronymic);
            cmd.Parameters.AddWithValue("@hbd", req.HBD);
            cmd.Parameters.AddWithValue("@login", req.Login);
            cmd.Parameters.AddWithValue("@password", req.Password);

            try {
                
                return (int)(await cmd.ExecuteScalarAsync())!;

            }catch (SqlException ex) when (ex.Number is 2627 or 2601) { return null; };
        }

        public async Task<int?> CheckCredentialsAsync(string login, string password)
        {
            await using var conn = _database.GetConnection();
            await conn.OpenAsync();

            await using var cmd = new SqlCommand("SELECT id FROM dbo.BankClient WHERE login=@login  AND password =@password", conn);
            cmd.Parameters.AddWithValue("@Login", login);
            cmd.Parameters.AddWithValue("@password", password);

            var result = await cmd.ExecuteScalarAsync();    
            return result is null ? null : (int)result;
        }

        private ClientInfoDto Map(SqlDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            FirstName = reader.GetString(1),
            LastName = reader.GetString(2),
            Patronymic = reader.GetString(3),
            HBD = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
            Login = reader.GetString(5),
        };

        public Task<List<ClientInfoDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}
 
           