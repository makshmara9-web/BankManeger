using BankManeger.Patterns.ChainOfResponsibility;
using System.Threading.Tasks;

class CheckingForCompleteness : Approver
{
    protected override string Name => "не  полностью заполненной инфомации";

    protected override bool CanApprov(decimal sum, AdditionalInfoClient infoClient)
    {

        if(infoClient == null) return false;

        if (string.IsNullOrWhiteSpace(infoClient.Email)) return false;
        if (infoClient.PhoneNumber == null) return false;
        if (infoClient.Work == null) return false;
        if (infoClient.MonthlyIncome == null) return false;

        return true;
    }

}

class CheckForAnExcessivelyLargeLoan : Approver
{
    protected override string Name => "Не корректной сумме кредита (для запрошения такой суммы обратитесь в тех поддержку)";

    protected override bool CanApprov(decimal sum, AdditionalInfoClient infoClient)
    {
        if (sum > (decimal)Math.Pow(10, 10))
        {
            return false;
        }

        return true;
    }
}