using System.ComponentModel.DataAnnotations;

namespace OnlineShopBackendApp.Model
{
    // ProductScenarios - методы работы с товарами
    public class ProductScenarios
    {
        // репозиторий работы с товарами
        private readonly IProductRepository _productRepository;

        public ProductScenarios(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // AddAsync - добавление нового товара
        // вход: заполненный объект товара
        // выход: - либо исключение
        public async Task AddAsync(Product product)
        {
            Product? clone = await _productRepository.FindAsync(product.Header.ArticleNumber);
            if (clone != null)
            {
                throw new InvalidOperationException($"Product {product.Header.Title} already exists");
            }
            await _productRepository.AddAsync(product);
        }

        // RemoveAsync - удаление товара
        // вход: артикул товара
        // выход: - либо исключение
        public async Task RemoveAsync(string article)
        {
            Product? removed = await _productRepository.GetAsync(article);
            if (removed == null)
            {
                throw new InvalidOperationException($"product '{article}' does not exists");
            }
            await _productRepository.RemoveAsync(article);
        }

        // EditAsync - редактирование товара
        // вход: объект товара с существующим артикулом и новыми полями
        // выход: - либо исключение
        public async Task EditAsync(Product product)
        {
            Product? updated = await _productRepository.GetAsync(product.Header.ArticleNumber);
            if (updated == null)
            {
                throw new InvalidOperationException($"product '{product.Header.ArticleNumber}' does not exists");
            }
            await _productRepository.UpdateAsync(product);
        }

        // ListAllAsync - получение списка товаров
        // вход: -
        // выход: список заголовков товаров
        public async Task<List<ProductHeader>> ListAllAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        // GetAsync - получение товара по артикулу
        // вход: артикул товара
        // выход: товар либо ProductNotFoundException 
        public async Task<Product> GetAsync(string article)
        {
            return await _productRepository.GetAsync(article);
        }
    }
}
