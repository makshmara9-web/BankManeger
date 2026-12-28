namespace BankManeger.Models
{
    public class ClientDashboardDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Patronymic { get; set; }
        public string? Login { get; set; }
        public int? ActiveCredit { get; set; }
        public int? TotalDebt { get; set; }
        public int? OverduePaymentCount { get; set; }
        public DateTime? NearestPaymentDate { get; set; }


        public int? IdCredit { get; set; }
        public string? Industry { get; set; }
        public double? CreditAmount { get; set; }
        public double? RepaidAmount { get; set; }
        public double? InterestRate { get; set; }
        public DateTime? DateOfReceipt { get; set; }

    }
}
