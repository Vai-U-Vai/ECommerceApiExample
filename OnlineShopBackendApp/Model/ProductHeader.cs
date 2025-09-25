namespace OnlineShopBackendApp.Model
{
    // ProductHeader - заголовок товара
    public class ProductHeader
    {
        // артикул
        public string ArticleNumber { get; set; } = string.Empty;
        // наименование товара
        public string Title { get; set; } = string.Empty;
        // цена
        public decimal Price { get; set; }

        public ProductHeader() { }

        public override string ToString()
        {
            return $"{ArticleNumber} - {Title} - {Price}";
        }
    }
}
