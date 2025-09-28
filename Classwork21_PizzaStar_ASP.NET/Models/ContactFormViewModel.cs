using System.ComponentModel.DataAnnotations;

namespace Classwork21_PizzaStar_ASP.NET.Models
{
    public class ContactFormViewModel
    {
        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Некорректный телефон")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Введите сообщение")]
        public string Message { get; set; }
    }
}
