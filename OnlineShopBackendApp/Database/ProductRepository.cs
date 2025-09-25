using Microsoft.EntityFrameworkCore;
using OnlineShopBackendApp.Model;
using OnlineShopBackendApp.Model.Errors;
using OnlineShopBackendApp.Model.Exceptions;

namespace OnlineShopBackendApp.Database
{
    // ProductRepository - репоизторий работы с товарами
    public class ProductRepository : IProductRepository
    {
        // менеджер для работы с БД
        private readonly ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Product product)
        {    
            int? categoryId = null;
            if (product.Category != null)
            {
                DbCategory dbCategory = await _db.Categories.FirstAsync(c => c.Title == product.Category.Title);
                categoryId = dbCategory.Id;
            }

            DbProduct dbProduct = new DbProduct()
            {
                ArticleNumber = product.Header.ArticleNumber,
                Title = product.Header.Title,
                Price = product.Header.Price,
                Description = product.Description,
                Quantity = product.Quantity,
                CategoryId = categoryId,
            };

            await _db.Products.AddAsync(dbProduct);
            await _db.SaveChangesAsync();
        }

        public async Task<List<ProductHeader>> FilterByCategoryAsync(string categoryCode)
        {
            // найти категорию
            DbCategory? category = await _db.Categories
                .Include(category => category.Products)
                .FirstOrDefaultAsync(c => c.Code == categoryCode);
            if (category == null)
            {
                // категория не найдена по коду
                throw new CategoryNotFoundException();
            }
            if (category.Products == null)
            {
                // фатальная ошибка
                throw new NullReferenceException("category products was null");
            }
            // берем все товары категории в нужном виде
            return category.Products.Select(product => new ProductHeader()
            {
                ArticleNumber = product.ArticleNumber,
                Title = product.Title,
                Price = product.Price,
            }).ToList();
        }

        public async Task<Product> GetAsync(string articleNumber)
        {
            DbProduct? dbProduct = await _db.Products
                .FirstOrDefaultAsync(p => p.ArticleNumber == articleNumber);
            if (dbProduct == null)
            {
                throw new ProductNotFoundException(articleNumber);
            }
            return await MapDbProductToProduct(dbProduct);
        }

        public async Task<List<ProductHeader>> GetAllAsync()
        {
            return await _db.Products.Select(p => new ProductHeader()
            {
                ArticleNumber = p.ArticleNumber,
                Title = p.Title,
                Price = p.Price,
            }).ToListAsync();
        }

        public async Task RemoveAsync(string articleNumber)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(Product product)
        {
            throw new NotImplementedException();
        }

        public async Task<Product?> FindAsync(string articleNumber)
        {
            DbProduct? dbProduct = await _db.Products
                .FirstOrDefaultAsync(p => p.ArticleNumber == articleNumber);
            if (dbProduct == null)
            {
                return null;
            }
            return await MapDbProductToProduct(dbProduct);
        }

        private async Task<Product> MapDbProductToProduct(DbProduct dbProduct)
        {
            Product product = new Product()
            {
                Header = new ProductHeader()
                {
                    ArticleNumber = dbProduct.ArticleNumber,
                    Title = dbProduct.Title,
                    Price = dbProduct.Price
                },
                Description = dbProduct.Description,
                Quantity = dbProduct.Quantity
            };
            if (dbProduct.CategoryId != null)
            {
                // если у товара есть  категория
                DbCategory dbCategory = await _db.Categories
                    .FirstAsync(c => c.Id == dbProduct.CategoryId.Value);
                product.Category = new Category() { Title = dbCategory.Title };
            }
            return product;
        }
    }
}
