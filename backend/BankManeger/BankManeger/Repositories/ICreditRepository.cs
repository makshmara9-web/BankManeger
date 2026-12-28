using BankManeger.Models;

namespace BankManeger.Repositories
{
    public interface ICreditRepository
    {
        Task<CreditSummary?> GetClientDashboardAsync(int clientId);
    }
}
