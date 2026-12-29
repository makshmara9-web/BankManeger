using BankManeger.Patterns.ChainOfResponsibility;
using System.Threading.Tasks;

class CheckingForCompleteness : Approver
{
    protected override string Name => "не  полностью заполненной инфомации";

    protected override bool CanApprov(decimal sum, AdditionalInfoClient infoClient)
    {

        if(infoClient == null) return false;

        if (infoClient.Email == "0" || infoClient.Email == null) return false;
        if (infoClient.PhoneNumber == null || infoClient.PhoneNumber == "0") return false;
        if (infoClient.Work == null || infoClient.Work == "0") return false;
        if (infoClient.MonthlyIncome == null ) return false;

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