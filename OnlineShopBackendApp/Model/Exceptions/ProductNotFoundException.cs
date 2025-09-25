namespace OnlineShopBackendApp.Model.Errors
{
    // ProductNotFoundException - ошибка отсутствия товара в хранилище
    public class ProductNotFoundException : ApplicationException
    {
        private readonly string articleNumber;
        private string ArticleNumber { get => articleNumber; }

        public ProductNotFoundException(string articleNumber)
            : base($"product with article number '{articleNumber}' not found")
        {
            this.articleNumber = articleNumber;
        }
    }
}
