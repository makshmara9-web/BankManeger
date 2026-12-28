namespace BankManeger.Models
{
    public class RegisterRequestsDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Patronymic { get; set; } = "";    
        public DateTime? HBD   { get; set; }
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";

    }
}
