using BankManeger.Models;
using BankManeger.Repositories;

namespace BankManeger.Patterns.Facade
{
    public class MyCreditFacade : IMayCreditFacade
    {
        private ICreditRepository _creditRepository;
        public MyCreditFacade(ICreditRepository creditRepository)
        {

            _creditRepository = creditRepository;

        }

        public async Task<CreditSummary> GetDashboardAsynk(int id)
        {
            var credit = await _creditRepository.GetClientDashboardAsync(id);

            if (credit is null)
            {
                return new CreditSummary
                {
                    ActiveCredits = 0,
                    TotalRepaidCreditCount = 0,
                    TotalDebt = 0,
                    OverdueCount = 0,
                    TotalCreditAmount = 0

                };
            }

            return new CreditSummary
            {
                ActiveCredits = credit.ActiveCredits,
                TotalRepaidCreditCount = credit.TotalRepaidCreditCount,
                TotalDebt = credit.TotalDebt,
                OverdueCount = credit.OverdueCount,
                TotalCreditAmount = credit.TotalCreditAmount

            };


        }
    }
}
