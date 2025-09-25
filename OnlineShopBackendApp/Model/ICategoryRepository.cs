namespace OnlineShopBackendApp.Model
{
    // ICategoryRepository - интерфейс репозитория (хранилища) категорий
    public interface ICategoryRepository
    {
        // добавление новой категории
        Task AddAsync(Category category);

        // удаление категории
        Task RemoveAsync(string code);

        // обновление категории
        Task UpdateAsync(string code, Category category);

        // получение всех записей
        Task<List<Category>> GetAllAsync();

        // получение записи
        Task<Category?> GetAsync(string code);
    }
}
