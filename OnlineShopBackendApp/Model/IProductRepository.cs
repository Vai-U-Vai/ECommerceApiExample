namespace OnlineShopBackendApp.Model
{
    // IProductRepository - интерфейс репозитория товаров
    public interface IProductRepository
    {
        // фильтрация по категории
        Task<List<ProductHeader>> FilterByCategoryAsync(string categoryCode);

        // получение товара по артиклу
        // возвращает товар либо ProductNotFoundException если товар не найден
        Task<Product> GetAsync(string articleNumber);

        // поиск товара по артиклу
        Task<Product?> FindAsync(string articleNumber);

        // получение всех товаров
        Task<List<ProductHeader>> GetAllAsync();

        // добавление товара
        Task AddAsync(Product product);

        // удаление товара
        Task RemoveAsync(string articleNumber);

        // обновление товара
        Task UpdateAsync(Product product);
    }
}
