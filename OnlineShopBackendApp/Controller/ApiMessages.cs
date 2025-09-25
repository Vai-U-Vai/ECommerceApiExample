namespace OnlineShopBackendApp.Controller
{
    // ErrorMessage - сообщение ошибки приложения
    public record ErrorMessage(string Type, string Message);

    // StringMessage - строковое сообщение API
    public record StringMessage(string Message);

    // CategoryPreviewMessage - API preview для категории
    public record CategoryPreviewMessage(string Title, string Uri);

    // CategoryTitleMessage - сообщение для Title категории
    public record CategoryTitleMessage(string Title);
}
