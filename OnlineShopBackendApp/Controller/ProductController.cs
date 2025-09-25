using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Model;
using OnlineShopBackendApp.Model.Errors;

namespace OnlineShopBackendApp.Controller
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductScenarios _productScenarios;

        public ProductController(ProductScenarios productScenarios)
        {
            _productScenarios = productScenarios;
        }

        [HttpGet("{article}")]
        public async Task GetAsync(string article)
        {
            try
            {
                // получим и вернем товар
                Product product = await _productScenarios.GetAsync(article);
                await HttpContext.Response.WriteAsJsonAsync(product);
            } catch (ProductNotFoundException ex)
            {
                // вернем сообщение об ошибке не найденного товара
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                ErrorMessage responseMessage = new ErrorMessage(
                    Type: ex.GetType().Name, 
                    Message: ex.Message
                );
                await HttpContext.Response.WriteAsJsonAsync(responseMessage);
            }
        }

        [HttpGet]
        public async Task<List<ProductHeader>> ListAllAsync()
        {
            return await _productScenarios.ListAllAsync();
        }
        
        [HttpPost]
        public async Task AddAsync(Product product)
        {
            await _productScenarios.AddAsync(product);
            HttpContext.Response.StatusCode = StatusCodes.Status204NoContent;
        }
    }
}
