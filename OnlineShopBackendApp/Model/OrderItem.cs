namespace OnlineShopBackendApp.Model
{
    //Для вывода чека
    public class OrderItem
    {
        public string ProductTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
