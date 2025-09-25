namespace OnlineShopBackendApp.Model
{
    // Category - сущность, описывающая категорию
    public class Category
    {
        public const int MAX_TITLE_LENGTH = 30;
        // уникальный внутренний код категории
        public string Code { get; set; } = string.Empty;
        // наименование категории
        public string Title { get; set; } = string.Empty;

        public Category() { }

        public override string ToString()
        {
            return Title;
        }
    }
}
