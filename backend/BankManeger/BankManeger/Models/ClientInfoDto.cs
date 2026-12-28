public class ClientInfoDto     
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Patronymic { get; set; } = "";
    public string Login { get; set; }
    public DateTime? HBD { get; set; }
}