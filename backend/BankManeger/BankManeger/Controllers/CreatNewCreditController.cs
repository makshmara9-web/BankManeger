using Microsoft.AspNetCore.Mvc;
using BankManeger.Patterns.ChainOfResponsibility;
using BankManeger.Patterns.FacadeCreditHtml;
using BankManeger.Repositories.AditionalInfoClient;
using BankManeger.Models;
namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/creatnewcredit")]
    public class CreatNewCreditController : Controller
    {
    
        private Approver _approver;
        private IcreatCredit _concretcreatcredit;
        private IAditionalInfo _aditionalInfo;
        private IconcretCredit _concretCredit;

        public CreatNewCreditController(Approver approver, IcreatCredit creatCredit, IAditionalInfo aditionalInfo, IconcretCredit concretCredit) { 
            this._approver = approver;
            this._concretcreatcredit = creatCredit;
            this._aditionalInfo = aditionalInfo;
            this._concretCredit = concretCredit;
        }

        [HttpPost("creatcredit")]
            public async Task<IActionResult> Сreatcredit([FromBody] CreatClientCredit concretcredit)
            {

                AdditionalInfoClient res = await  _aditionalInfo.Selectaditionalinfo(concretcredit.Id);

                string prov =  _approver.Handle(concretcredit.sumcredit,res);

                if (prov == "Кредит успешно одобрен")
                {
                    string info = await _concretcreatcredit.ConcretCredit(concretcredit.Id, concretcredit);
                    return Ok(new { massage = prov,info});

                }
                else return BadRequest(prov);
        }

        [HttpGet("{clientId:int}")]
        public async Task<CreditSummary?> GetClientCreditSummary(int clientId)
        {

             return await _concretCredit.getClientCreditSummary(clientId);


        }



    }
}
