using BankManeger.Patterns.Facade;
using Microsoft.AspNetCore.Mvc;

namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : Controller
    {
       private readonly IDashboardFacade _boardFacade;
       
       public DashboardController(IDashboardFacade boardFacade) => _boardFacade = boardFacade;

       [HttpGet("{clientId:int}")]
       public async Task<IActionResult> Get(int clientId)
        {
            var data = await _boardFacade.GetDashboardAsynk(clientId);
            return data == null ? NotFound() : Ok(data);
        }

    }
}
