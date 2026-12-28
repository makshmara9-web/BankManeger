using BankManeger.Models;

namespace BankManeger.Repositories
{
    public interface IBankClientRepository
    {
        Task<ClientInfoDto?> GetByIdAsync(int id);
        Task<List<ClientInfoDto>> GetAllAsync();
        Task<int?> RegisterClientAsync(RegisterRequestsDto req);
        Task<int?> CheckCredentialsAsync(string login, string password);
    }
}
