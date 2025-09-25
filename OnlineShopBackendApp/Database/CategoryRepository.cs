using Microsoft.EntityFrameworkCore;
using OnlineShopBackendApp.Model;
using System.Runtime.InteropServices;

namespace OnlineShopBackendApp.Database
{
    // CategoryRepository - репозиторий для работы с категориями
    public class CategoryRepository : ICategoryRepository
    {
        // менеджер для работы с БД
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Category category)
        {
            await _db.Categories.AddAsync(new DbCategory { 
                Title = category.Title, 
                Code = category.Code 
            });
            await _db.SaveChangesAsync();
        }

        public async Task<Category?> GetAsync(string code)
        {
            DbCategory? category = await _db.Categories.FirstOrDefaultAsync(c => c.Code == code);
            if (category == null)
            {
                return null;
            }
            return new Category() { 
                Title = category.Title,
                Code = category.Code
            };
        }

        public async Task<List<Category>> GetAllAsync()
        {
            List<DbCategory> categories = await _db.Categories.ToListAsync();
            return categories
                .Select(c => new Category() { Title = c.Title, Code = c.Code })
                .ToList();
        }

        public async Task RemoveAsync(string code)
        {
            DbCategory category = await _db.Categories.FirstAsync(c => c.Code == code);
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            
        }

        public async Task UpdateAsync(string code, Category category)
        {
            DbCategory dbCategory = await _db.Categories.FirstAsync(c => c.Code == code);
            dbCategory.Title = category.Title;
            dbCategory.Code = category.Code;
            await _db.SaveChangesAsync();
        }
    }
}
