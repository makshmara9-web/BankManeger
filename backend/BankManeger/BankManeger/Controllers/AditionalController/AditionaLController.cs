using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BankManeger.Repositories.AditionalInfoClient;

namespace BankManeger.Controllers.AditionalController
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class AditionaLController: Controller
    {
        private readonly IAditionalInfo _aditionalInfo;

        public AditionaLController(IAditionalInfo aditionalInfo)
        {
            _aditionalInfo = aditionalInfo;
        }

        [HttpPost("aditional")]

        public async Task<IActionResult> addaditionaldata([FromBody] AdditionalInfoClient aditional) 
        {

            return await _aditionalInfo.Setaditionalinfo(aditional) == -1 ? NotFound() : Ok();

        }


        [HttpGet("aditional/{id}")]

        public async Task<IActionResult> getaditionaldata(int id)
        {
            var data = await _aditionalInfo.Selectaditionalinfo(id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }

    }
}
