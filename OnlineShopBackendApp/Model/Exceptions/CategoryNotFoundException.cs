namespace OnlineShopBackendApp.Model.Exceptions
{
    // CategoryNotFoundException - ошибка отсутствия категории в хранилище
    public class CategoryNotFoundException : ApplicationException
    {
        private readonly string title;
        private string message = string.Empty;

        private string Title { get => title; }
        public override string Message => message;

        public CategoryNotFoundException(string title="unknown")
        {
            message = "category not found";
            if (title != "unknown")
            {
                message = $"category with title '{title}' not found";
            }
            this.title = title;
        }
    }
}
