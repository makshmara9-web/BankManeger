using BankManeger.Models;

namespace BankManeger.Patterns.Facade
{
    public interface IDashboardFacade
    {
        public Task<ClientDashboardDto?> GetDashboardAsynk(int idClien);
    }
}


