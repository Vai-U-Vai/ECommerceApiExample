namespace OnlineShopBackendApp.Model.Exceptions
{
    // CategoryAlreadyExistsException - ошибка существования категории в хранилище
    public class CategoryAlreadyExistsException : ApplicationException
    {
        private readonly string title;
        private string Title { get => title; }

        public CategoryAlreadyExistsException(string title)
            : base($"category with title '{title}' already exists")
        {
            this.title = title;
        }
    }
}
