using System.ComponentModel.DataAnnotations;

namespace BankManeger.Models
{
    public class BankClientCreat
    {
        [Required(ErrorMessage = "Обязательно для заполнения")]
        public string FirstName { get; set; }
        
        [Required(ErrorMessage = "Обязательно для заполнения")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Обязательно для заполнения")]     
        public string login { get; set; }
        
        [Required(ErrorMessage = "Обязательно для заполнения")]
        public string password { get; set; }

        [Required(ErrorMessage = "Обязательно для заполнения")]
        public DateTime HBD { get; set; }

    }
}
