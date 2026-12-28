using BankManeger.Models;

namespace BankManeger.Repositories
{
    public interface ICreditPersonRepository
    {
        Task<ClientDashboardDto?> GetConcretCreditPerson(int clientId);
    }
}
