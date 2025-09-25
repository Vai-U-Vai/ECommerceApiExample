using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Database;
using OnlineShopBackendApp.Model;
using System.Threading.Tasks;

namespace OnlineShopBackendApp.Controller
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderScenarios _orderScenarios;

        public OrderController(OrderScenarios orderScenarios)
        {
            _orderScenarios = orderScenarios;
        }

        private IActionResult MapErrorMessageToActionResult<T>(OperationResult<T> result) where T : class
        {
            return result.ErrorType switch
            {
                ErrorMessages.ProductNotFound => NotFound(result.ErrorMessage),
                ErrorMessages.ClientNotFound => NotFound(result.ErrorMessage),
                ErrorMessages.OrderNotFound => NotFound(result.ErrorMessage),
                ErrorMessages.NoOrders => NotFound(result.ErrorMessage),
                ErrorMessages.OrderProductNotFound => NotFound(result.ErrorMessage),
                ErrorMessages.OutOfStock => Conflict(result.ErrorMessage),                
                ErrorMessages.OrderIsCompleted => Conflict(result.ErrorMessage),
                _ => BadRequest("Unknown error occurred.")
            };
        }
        private IActionResult GetResult<T>(OperationResult<T> result) where T : class
        {
            if (!result.Success)
            {
               
                    return MapErrorMessageToActionResult(result);
               
               // return BadRequest(result.ErrorMessage); // Для неизвестных ошибок
            }
            return Ok(result.Data);
        }


        //-------------------------- создать заказ  --------------------------
        [HttpPost("{clientId}")]
        public async Task<IActionResult> CreateOrder(int clientId, [FromBody] Order order)
        {            
            order.ClientId = clientId;
            var result = await _orderScenarios.CreateOrderAsync(order);
            return GetResult(result);          
        }



        // Вспомогательный класс для добавления товара
        public class ProductInOrderRequest
        {
            public int OrderId { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; } = 1;
        }
        //-------------------------- добавить продукт --------------------------
        [HttpPost("add-product")]
        public async Task<IActionResult> AddProductToOrderAsync([FromBody] ProductInOrderRequest request)
        {
            var result = await _orderScenarios.AddProductToOrderAsync(request.OrderId, request.ProductId, request.Quantity);
            return GetResult(result);
        }


        [HttpPost("complete/{orderId}")]
        public async Task<IActionResult> CompleteAsync(int orderId)
        {

            var result = await _orderScenarios.CompleteAsync(orderId);
            return GetResult(result);
        }

        //-------------------------- получить заказы по id клиента --------------------------------
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetOrdersByClientIdAsync(int clientId)
        {
            var result = await _orderScenarios.GetOrdersByClientIdAsync(clientId);
            return GetResult(result);
        }

        //------------------------------------ получить заказ по id заказа -----------------------
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderByIdAsync(int orderId)
        {
            var result = await _orderScenarios.GetOrderByIdAsync(orderId);
            return GetResult(result);
        }

        //-------------------------- получить все заказы  --------------------------
        [HttpGet]
        public async Task<IActionResult> GetOrdersAsync()
        {
            var result = await _orderScenarios.GetOrdersAsync();
            return GetResult(result);
        }
        //-------------------------- получить чек  --------------------------
        [HttpGet("prise/{orderId}")]
        public async Task<IActionResult> GetPriseInfoByOrderIdAsync(int orderId)
        {
            var result = await _orderScenarios.GetPriseInfoByOrderIdAsync(orderId);
            return GetResult(result);
        }

        //-------------------------- Редактировать заказы по id --------------------------
        [HttpPatch]
        public async Task<IActionResult> UpdateByOrderIdAsync([FromBody] Order order)
        {
            var result = await _orderScenarios.UpdateByOrderIdAsync(order);
            return GetResult(result);
        }
     
        //-------------------------- удалить продукт из заказа  --------------------------
        [HttpDelete]
        public async Task<IActionResult> RemoveProductFromOrderAsync([FromBody] ProductInOrderRequest request)
        {
            var result = await _orderScenarios.RemoveProductFromOrderAsync(request.OrderId, request.ProductId);
            return GetResult(result);
        }
    }
}
