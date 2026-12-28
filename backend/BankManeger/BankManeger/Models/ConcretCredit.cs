namespace BankManeger.Models
{
    public class ConcretCredit
    {
        public int? IdCredit { get; set; }
        public string? Industry { get; set; }
        public float? CreditAmount { get; set; }
        public float? RepaidAmount { get; set; }
        public float? InterestRate { get; set; }
        public DateTime? DateOfReceipt { get; set; }

    }
}
