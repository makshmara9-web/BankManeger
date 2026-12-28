using BankManeger.Models;
using BankManeger.Repositories;

namespace BankManeger.Patterns.Facade
{
    public class ClientDashboardFacade : IDashboardFacade 
    {
        private IBankClientRepository _bankClientRepository;
        private ICreditRepository _creditRepository;
        private ICreditPersonRepository _creditPersonRepository;
        public ClientDashboardFacade(IBankClientRepository bankClientRepository, 
            ICreditRepository creditRepository, ICreditPersonRepository creditPersonRepository)
        {
            _bankClientRepository = bankClientRepository;
            _creditRepository = creditRepository;
            _creditPersonRepository = creditPersonRepository;
        }

        public async Task<ClientDashboardDto?> GetDashboardAsynk(int id)
        {
            var client =await _bankClientRepository.GetByIdAsync(id);
            
            if (client is null) return null;

            var credit = await _creditRepository.GetClientDashboardAsync(id);

            var clientCredit = await _creditPersonRepository.GetConcretCreditPerson(id);


            if (credit  is null )
            {
                return new ClientDashboardDto
                {
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    Patronymic = client.Patronymic,
                    Login = client.Login,
                    ActiveCredit = 0,
                    TotalDebt = 0,
                    OverduePaymentCount = 0,
                    NearestPaymentDate = null,

                    IdCredit = 0,
                    Industry = "",
                    CreditAmount = 0,
                    RepaidAmount = 0,
                    InterestRate = 0,
                    DateOfReceipt = null

                };
            }

            if(clientCredit is null )
            {
                return new ClientDashboardDto
                {
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    Login = client.Login,
                    ActiveCredit = credit.ActiveCredits,
                    TotalDebt = (int)credit.TotalDebt,
                    OverduePaymentCount = credit.OverdueCount,
                    NearestPaymentDate = credit.NearestPaymentDate,

                    IdCredit = 0,
                    Industry = "",
                    CreditAmount = 0,
                    RepaidAmount = 0,
                    InterestRate = 0,
                    DateOfReceipt = null

                };
            }

            return new ClientDashboardDto
            {
                FirstName = client.FirstName,
                LastName = client.LastName,
                Login = client.Login,
                ActiveCredit = credit.ActiveCredits,
                TotalDebt = (int)credit.TotalDebt,
                OverduePaymentCount = credit.OverdueCount,
                NearestPaymentDate = credit.NearestPaymentDate,

                IdCredit = clientCredit.IdCredit,
                Industry = clientCredit.Industry,
                CreditAmount = clientCredit.CreditAmount,
                RepaidAmount = clientCredit.RepaidAmount,
                InterestRate = clientCredit.InterestRate,
                DateOfReceipt = clientCredit.DateOfReceipt

            };


        }
    }
}
