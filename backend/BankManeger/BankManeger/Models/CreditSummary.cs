namespace BankManeger.Models
{
    public class CreditSummary
    {
        public decimal TotalCreditAmount {get; set;}
        public int TotalRepaidCreditCount { get; set; }
        public int ActiveCredits { get; set; }
        public double TotalDebt { get; set; }
        public int OverdueCount { get; set; }
        public DateTime NearestPaymentDate { get; set; }
    }
}
