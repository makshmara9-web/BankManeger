
using Microsoft.AspNetCore.Mvc;
using BankManeger.Patterns.FacadeCreditHtml;
using Microsoft.AspNetCore.Identity;

namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AllCreditController : ControllerBase
    {

        IconcretCredit _clientcredit;

        public AllCreditController(IconcretCredit clientcredit)=> _clientcredit = clientcredit;

        [HttpGet("{clientid:int}")]

        public async Task<IActionResult?> Get(int clientid)
        {
            var data = await _clientcredit.concretcredit(clientid);
            return data == null ? NotFound() : Ok(data);
        }
        

    }
}
