using BankManeger.Data;
using BankManeger.Models;
using BankManeger.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
      
    public class BankClientController : Controller
    {
        private readonly IBankClientRepository _repo;
        public BankClientController(IBankClientRepository repo) => _repo = repo;


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _repo.GetByIdAsync(id);
            return client == null ? NotFound():Ok(client);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
    }

}
