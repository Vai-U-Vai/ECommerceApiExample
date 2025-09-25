namespace OnlineShopBackendApp.Model
{
    // Product - сущность, описывающая продукт
    public class Product
    {
        // заголовок продукта
        public ProductHeader Header { get; set; } = new ProductHeader();
        // описание
        public string Description { get; set; } = string.Empty;
        // кол-во единиц на складе
        public int Quantity { get; set; }
        // категория (nullable)
        public Category? Category { get; set; }

        public Product() { }

        public override string ToString()
        {
            return $"{Header} - {Quantity}";
        }
    }
}
