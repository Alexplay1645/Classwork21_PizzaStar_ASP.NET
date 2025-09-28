using Microsoft.AspNetCore.Identity;

namespace Classwork21_PizzaStar_ASP.NET.Models
{
    public class User : IdentityUser
    {
        public int Year { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
    }
}
