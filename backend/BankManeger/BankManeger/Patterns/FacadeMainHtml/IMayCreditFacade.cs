using BankManeger.Models;

namespace BankManeger.Patterns.Facade
{
    public interface IMayCreditFacade
    {
        public Task<CreditSummary> GetDashboardAsynk(int idClien);
    }
}


