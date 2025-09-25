using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OnlineShopBackendApp.Database
{
    // DbProduct - database-сущность товара
    [Index(nameof(ArticleNumber), IsUnique = true)]
    public class DbProduct
    {
        public int Id { get; set; }
        public string ArticleNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Цена должна быть положительной")]
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        [Range(0, int.MaxValue, ErrorMessage = "Количество должно быть положительным")]
        public int Quantity { get; set; }

        // связи
        public int? CategoryId { get; set; }
        public DbCategory? Category { get; set; }
        [JsonIgnore]
        public ICollection<OrderProduct>? OrderProducts { get; set; }

        public DbProduct() { }

    }
}
