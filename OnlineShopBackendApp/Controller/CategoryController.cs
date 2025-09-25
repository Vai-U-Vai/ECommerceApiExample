using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Database;
using OnlineShopBackendApp.Model;
using OnlineShopBackendApp.Model.Exceptions;

namespace OnlineShopBackendApp.Controller
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryScenarios _categoryScenarios;

        public CategoryController(CategoryScenarios categoryScenarios)
        {
            _categoryScenarios = categoryScenarios;
        }

        [HttpGet]
        public async Task<List<CategoryPreviewMessage>> ListAllAsync()
        {
            List<Category> categories = await _categoryScenarios.ListAllAsync();
            return categories
                .Select(BuildCategoryPreviewMessage)
                .ToList();
        }

        [HttpPost]
        public async Task AddAsync(CategoryTitleMessage categoryTitleMessage)
        {
            try
            {
                // добавить новую категорию
                Category category = await _categoryScenarios.AddAsync(categoryTitleMessage.Title);
                // установить статус-код ответа
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                CategoryPreviewMessage responseMessage = BuildCategoryPreviewMessage(category);
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            } catch (CategoryAlreadyExistsException ex)
            {
                ErrorMessage responseMessage = new ErrorMessage(Type: ex.GetType().Name, ex.Message);
                HttpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
        }

        [HttpGet("{code}")]
        public async Task ListCategoryProductsAsync(string code)
        {
            try
            {
                List<ProductHeader> categoryProducts = await _categoryScenarios.ListCategoryProductsAsync(code);
                await HttpContext.Response.WriteAsJsonAsync(categoryProducts);
            } catch (CategoryNotFoundException ex)
            {
                ErrorMessage responseMessage = new ErrorMessage(ex.GetType().Name, ex.Message);
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
        }

        [HttpDelete("{code}")]
        public async Task RemoveCategoryAsync(string code)
        {
            try
            {
                await _categoryScenarios.RemoveAsync(code);
                HttpContext.Response.StatusCode = StatusCodes.Status204NoContent;
            }
            catch (CategoryNotFoundException ex)
            {
                ErrorMessage responseMessage = new ErrorMessage(ex.GetType().Name, ex.Message);
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
            catch (ProhibitedRemovingException ex)
            {
                ErrorMessage responseMessage = new ErrorMessage(ex.GetType().Name, ex.Message);
                HttpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
        }

        [HttpPatch("{code}")]
        public async Task EditCategoryTitleAsync(string code, CategoryTitleMessage categoryTitleMessage)
        {
            try
            {
                // отредактировать категорию
                Category category = await _categoryScenarios.EditAsync(code, categoryTitleMessage.Title);
                // установить статус-код ответа
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                CategoryPreviewMessage responseMessage = BuildCategoryPreviewMessage(category);
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
            catch (CategoryNotFoundException ex)
            {
                ErrorMessage responseMessage = new ErrorMessage(Type: ex.GetType().Name, ex.Message);
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
            catch (CategoryAlreadyExistsException ex)
            {
                ErrorMessage responseMessage = new ErrorMessage(Type: ex.GetType().Name, ex.Message);
                HttpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
        }

        // BuildCategoryPreviewMessage - вспомогательный метод для сборки сообщения превью категории
        private CategoryPreviewMessage BuildCategoryPreviewMessage(Category category)
        {
            // TODO: make code review
            return new CategoryPreviewMessage(
                    Title: category.Title,
                    Uri: $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}/api/categories/{category.Code}"
            );
        }
    }
}
