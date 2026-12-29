using BankManeger.Models;

namespace BankManeger.Patterns.FacadeCreditHtml
{
    public interface IconcretCredit
    {
        Task<List<ConcretCredit?>> concretcredit(int id);
        Task<CreditSummary?> getClientCreditSummary(int id);
    }
}
