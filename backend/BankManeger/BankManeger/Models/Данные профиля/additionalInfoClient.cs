using System.ComponentModel.DataAnnotations;

public class AdditionalInfoClient
{
    public int Id { get; set; }

    //[Required(ErrorMessage = "Обязательно для заполнения")]
    //public string FirstName { get; set; }

    //[Required(ErrorMessage = "Обязательно для заполнения")]
    //public string LastName { get; set; }

    //[Required(ErrorMessage = "Обязательно для заполнения")]
    //public string Patronymic { get; set; }

    [Required(ErrorMessage = "Обязательно для заполнения")]
    public string HomeAddres{ get; set; }


    [Required(ErrorMessage = "Обязательно для заполнения")]
    [StringLength(50, MinimumLength = 20)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Обязательно для заполнения")]
    [StringLength(50, MinimumLength = 12)]
    public string PhoneNumber{ get; set; }

    public double? Trust{ get; set; }


    [Required(ErrorMessage = "Обязательно для заполнения")]
    public string Work{ get; set; }

    [Required(ErrorMessage = "Обязательно для заполнения")]
    public double MonthlyIncome { get; set; }

}