namespace OnlineShopBackendApp.Model
{
    // ITransliterator - интерфейс транслитерации строк
    public interface ITransliterator
    {
        // Transliterate - метод транслитерации строки
        string Transliterate(string source);
    }
}
