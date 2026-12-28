using BankManeger.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BankManeger.Controllers
{   
    [ApiController]
    [Route("api/[controller]")]
    public class ConcretCreditController : Controller
    {
        private ICreditPersonRepository _creditPersonRepository;
        public ConcretCreditController(ICreditPersonRepository creditPersonRepository) => _creditPersonRepository = creditPersonRepository;

        [HttpGet("{clientId:int}")]
        public async Task<IActionResult> GetById(int clientId)
        {
            var credit = _creditPersonRepository.GetConcretCreditPerson(clientId);

            return credit == null ? NotFound() : Ok(credit);
        }

    }
}
