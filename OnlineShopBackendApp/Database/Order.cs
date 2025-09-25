using System.Text.Json.Serialization;

namespace OnlineShopBackendApp.Database
{
    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; } 
        public bool IsCompleted { get; set; } = false;
        public int ClientId { get; set; }
        [JsonIgnore]
        public Client? Client { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; }
        public Order()
        {
            CreationDate = DateTime.Now;
        }
    }
}
