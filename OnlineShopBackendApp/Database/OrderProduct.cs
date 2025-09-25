using OnlineShopBackendApp.Model;
using System.Text.Json.Serialization;

namespace OnlineShopBackendApp.Database
{
    public class OrderProduct
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int ProductId {  get; set; }
        public DbProduct? Product { get; set; }
        public int OrderId {  get; set; }
        [JsonIgnore]
        public Order? Order { get; set; }
    }
}
