namespace BankManeger.Repositories.AditionalInfoClient
{
    public interface IAditionalInfo
    {

       Task<int> Setaditionalinfo(AdditionalInfoClient data);

       Task<AdditionalInfoClient> Selectaditionalinfo(int id);

    }
}
