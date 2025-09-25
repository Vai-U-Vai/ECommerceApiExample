using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Mail;

namespace OnlineShopBackendApp.Database
{
    // DbCategory - database сущность категории
    [Index(nameof(Title), IsUnique = true)]
    [Index(nameof(Code), IsUnique = true)]
    public class DbCategory
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        // связи
        public HashSet<DbProduct>? Products { get; set; }

        public DbCategory() { }
    }
}
