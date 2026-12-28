using System.ComponentModel.DataAnnotations;

public class CreatClientCredit
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Обязательно для заполнения")]
    [StringLength(50, MinimumLength =6)]
    public string targettake { get; set; }
    [Required(ErrorMessage = "Обязательно для заполнения")]
    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Сумма не может быть отрицательной")]
    public decimal sumcredit { get; set; }

    [Required(ErrorMessage = "Обязательно для заполнения")]
    public double procent{ get; set; }

    public string additionalinfo { get; set; }
}