using BankManeger.Models;
using BankManeger.Repositories;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly IBankClientRepository _client;
        public AuthController(IBankClientRepository client) { _client = client; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestsDto rq)
        {
            if (rq.Password.Length == 0 || string.IsNullOrWhiteSpace(rq.Login) 
                || string.IsNullOrWhiteSpace(rq.FirstName) || string.IsNullOrWhiteSpace(rq.LastName))
            {
                return BadRequest(new {error = "Заполните все поля пароль должен состоять хотябы из одного символа"});
            }

            var id = await _client.RegisterClientAsync(rq);
            return id is null? Conflict(new { error = "Такой логин уже занят" })
          : Ok(new { clientId = id });
        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] RegisterRequestsDto register)
        {
            var id = await _client.CheckCredentialsAsync(register.Login, register.Password);

            return id is null ? Unauthorized(new { error = "Неверный логин или пароль" }) : Ok(new {clientId = id});
        }

    }
}
