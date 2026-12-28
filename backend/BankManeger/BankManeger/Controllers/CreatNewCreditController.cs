using Microsoft.AspNetCore.Mvc;
using BankManeger.Patterns.ChainOfResponsibility;
using BankManeger.Repositories.AditionalInfoClient;
namespace BankManeger.Controllers
{
    [ApiController]
    [Route("api/creatnewcredit")]
    public class CreatNewCreditController : Controller
    {
    
        private Approver _approver;
        private IcreatCredit _concretcredit;
        private IAditionalInfo _aditionalInfo;
        public CreatNewCreditController(Approver approver, IcreatCredit creatCredit, IAditionalInfo aditionalInfo) { 
            this._approver = approver;
            this._concretcredit = creatCredit;
            this._aditionalInfo = aditionalInfo;
        }

        [HttpPost("creatcredit")]
        public async Task<string?> Сreatcredit([FromBody] CreatClientCredit concretcredit)
        {

            AdditionalInfoClient res = await  _aditionalInfo.Selectaditionalinfo(concretcredit.Id);

            string prov =  _approver.Handle(concretcredit.sumcredit,res);

            if (prov == "Кредит успешно одобрен")
            {
                string info = await _concretcredit.ConcretCredit(concretcredit.Id, concretcredit);
                return info;

            }
            else return prov;
        }


    }
}
