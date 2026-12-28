using BankManeger.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DatabaseController : Controller
    {
        private readonly DataBase _dataBase;
       
        public DatabaseController(DataBase dataBase)
        {
            _dataBase = dataBase;
        }

        [HttpGet("test")]
        public IActionResult TestConnection()
        {
            try
            {

                using var connection = _dataBase.GetConnection();

                connection.Open();

                return Ok("Подключение к MSSQL успешно!");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка подключения:");
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new
                {
                    Message = "Не удалось подключиться к базе данных",
                    Error = ex.Message
                });
            }
        }
    }
}
