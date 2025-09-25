namespace OnlineShopBackendApp.Model
{
    //Для вывода чека
    public class OrderReceipt
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int ClientId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public decimal TotalOrderPrice { get; set; }
    }
}
