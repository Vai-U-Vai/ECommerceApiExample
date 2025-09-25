using OnlineShopBackendApp.Attributes;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace OnlineShopBackendApp.Database
{
    [Index(nameof(Email), IsUnique = true)]

    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;
        
        [MinimumAge(18)]
        public DateTime BirthDate { get; set; }  
        public ICollection<Order>? Orders { get; set; }
    }
}
