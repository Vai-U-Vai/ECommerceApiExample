using OnlineShopBackendApp.Model.Exceptions;
using System.Text.RegularExpressions;

namespace OnlineShopBackendApp.Model
{
    // CategoryScenarios - методы работы с категориями
    public class CategoryScenarios
    {
        // репозиторий работы с категориями
        private readonly ICategoryRepository _categoryRepository; 
        // репозиторий работы с товарами
        private readonly IProductRepository _productRepository;
        // используемый транслитератор
        private readonly ITransliterator _transliterator;

        // конструктор
        public CategoryScenarios(
            ICategoryRepository categoryRepository, 
            IProductRepository productRepository,

            ITransliterator transliterator
        )
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _transliterator = transliterator;
        }

        // AddAsync - добавление категории
        // вход: наименование новой категории
        // выход: добавленная категория либо исключение в случае ошибки
        public async Task<Category> AddAsync(string title)
        {
            // удалить лишние пробелы
            Regex trimmer = new Regex(@"\s\s+");
            title = trimmer.Replace(title, " ").Trim();
            // посчитать код
            string code = _transliterator.Transliterate(title.ToLower().Replace(" ", "_"));
            // проверить наличие такой категории
            Category? clone = await _categoryRepository.GetAsync(code);
            if (clone != null)
            {
                throw new CategoryAlreadyExistsException(clone.Title);
            }
            Category category = new Category()
            {
                Title = title,
                Code = code
            };
            await _categoryRepository.AddAsync(category);
            return category;
        }

        // RemoveAsync - удаление категории
        // вход: код удаляемой категории
        // выход: - либо исключение
        public async Task RemoveAsync(string code)
        {
            List<ProductHeader> categoryProducts = await ListCategoryProductsAsync(code);
            if (categoryProducts.Count > 0)
            {
                throw new ProhibitedRemovingException("category contains products");
            }
            await _categoryRepository.RemoveAsync(code);
        }

        // EditAsync - редактирование категории (при изменении заголовка меняется код)
        // вход: код редактируемой категории и новый заголовок
        // выход: категория с обновленными полями либо исключение в случае ошибки
        public async Task<Category> EditAsync(string code, string newTitle)
        {
            Category? updated = await _categoryRepository.GetAsync(code);
            if (updated == null)
            {
                throw new CategoryNotFoundException();
            }
            // удалить лишние пробелы
            Regex trimmer = new Regex(@"\s\s+");
            newTitle = trimmer.Replace(newTitle, " ").Trim();
            // посчитать код
            string newCode = _transliterator.Transliterate(newTitle.ToLower().Replace(" ", "_"));
            // проверить наличие такой категории
            Category? clone = await _categoryRepository.GetAsync(newCode);
            if (clone != null)
            {
                throw new CategoryAlreadyExistsException(clone.Title);
            }
            Category category = new Category()
            {
                Code = newCode,
                Title = newTitle,
            };
            await _categoryRepository.UpdateAsync(code, category);
            return category;
        }

        // ListAllAsync - получить список категорий
        // вход: -
        // выход: список категорий
        public async Task<List<Category>> ListAllAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        // ListCategoryProductsAsync - получить товары категории
        // вход: наименование категории
        // выход: список заголовков товаров категории
        public async Task<List<ProductHeader>> ListCategoryProductsAsync(string code)
        {
            return await _productRepository.FilterByCategoryAsync(code);
        }
    }
}
