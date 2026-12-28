using BankManeger.Data;
using BankManeger.Models;
using BankManeger.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;
using System.ComponentModel;


namespace BankManeger.Repositories.AditionalInfoClient
{
    public class AditionalInfo:IAditionalInfo
    {
        private readonly DataBase _database;

        public AditionalInfo(DataBase database) => _database = database;

        public async Task<int> Setaditionalinfo(AdditionalInfoClient data)
        {

            using var conn = _database.GetConnection();

            await conn.OpenAsync();


            await using var cmd = new SqlCommand($"UPDATE client_details SET" +
            $"[home address]= @home," +
            $"[Email] = @email,[Phone] = @phone,[Work] =@work" +
            $",[MonthlyIncome] = @mothly " +
            $"WHERE [IdClient] = @id" ,conn);

            //cmd.Parameters.AddWithValue("first", data.FirstName);
            //cmd.Parameters.AddWithValue("last", data.LastName);
            //cmd.Parameters.AddWithValue("patron", data.Patronymic);
            cmd.Parameters.AddWithValue("home", data.HomeAddres);
            cmd.Parameters.AddWithValue("email", data.Email);
            cmd.Parameters.AddWithValue("phone", data.PhoneNumber);
            cmd.Parameters.AddWithValue("work", data.Work);
            cmd.Parameters.AddWithValue("mothly", data.MonthlyIncome);
            cmd.Parameters.AddWithValue("id", data.Id);


              var r  =  await cmd.ExecuteScalarAsync();
                if (r == null)
                {
                    return 1;
                }
                else return -1;


        }

        public async Task<AdditionalInfoClient>Selectaditionalinfo(int id)
        {

            using var conn = _database.GetConnection();

            await conn.OpenAsync();


            await using var cmd = new SqlCommand("SELECT [IdClient]" +
                " ,[home address],[Email]  ,[Phone],[Work]  " +
                " ,[MonthlyIncome] FROM client_details WHERE IdClient = @id", conn);


            cmd.Parameters.AddWithValue("id", id);

            await using var reader = await cmd.ExecuteReaderAsync();


            return await reader.ReadAsync() ? Map(reader) : null;

        }

        private AdditionalInfoClient Map(SqlDataReader reader)
        {
            return new AdditionalInfoClient
            {
                Id = (int)reader[0],
                HomeAddres = (string)reader[1],
                Email = (string)reader[2],
                PhoneNumber = (string)reader[3],
                Work = (string)reader[4],
                MonthlyIncome = (double)reader[5]
            };
        }

    }
}
