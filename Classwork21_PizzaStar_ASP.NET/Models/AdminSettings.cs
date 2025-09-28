using System.ComponentModel.DataAnnotations;

namespace Classwork21_PizzaStar_ASP.NET.Models
{
    public class AdminSettings
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string ContactEmail { get; set; }
    }
}
