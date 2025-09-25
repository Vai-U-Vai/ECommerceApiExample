using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Database;

namespace OnlineShopBackendApp.Model
{
    public class OrderScenarios
    {
        private readonly IOrderRepository _orderRepository;

        public OrderScenarios(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        //-------------------------- создать заказ  --------------------------
        public async Task<OperationResult<Order>> CreateOrderAsync(Order order)
        {
            return await _orderRepository.CreateOrderAsync(order);
        }

        //------------------------------------ получить заказ по id заказа -----------------------
        public async Task<OperationResult<Order>> GetOrderByIdAsync(int orderId)
        {
            return await _orderRepository.GetOrderByIdAsync(orderId);
        }
        //-------------------------- добавить продукт --------------------------
        public async Task<OperationResult<OrderProduct>> AddProductToOrderAsync(int orderId, int productId, int quantity)
        {
            return await _orderRepository.AddProductToOrderAsync(orderId, productId, quantity);
        }

        //-------------------------- закрыть заказ --------------------------
        public async Task<OperationResult<Order>> CompleteAsync(int orderId)
        {
            return await _orderRepository.CompleteAsync(orderId);
        }

        //-------------------------- получить заказы по id клиента --------------------------------
        public async Task<OperationResult<List<Order>>> GetOrdersByClientIdAsync(int clientId)
        {
            return await _orderRepository.GetOrdersByClientIdAsync(clientId);
        }
     

        //-------------------------- получить все заказы  --------------------------
        public async Task<OperationResult<List<Order>>> GetOrdersAsync()
        {
            return await _orderRepository.GetOrdersAsync();
        }

        //-------------------------- Редактировать заказы по id --------------------------
        public async Task<OperationResult<Order>> UpdateByOrderIdAsync(Order order)
        {
            return await _orderRepository.UpdateByOrderIdAsync(order);
        }

        //-------------------------- удалить продукт по id  --------------------------
        public async Task<OperationResult<DbProduct>> RemoveProductAsync(int productId)
        {
            return await _orderRepository.RemoveProductAsync(productId);
        }

        //-------------------- получить информацию о стоимости товаров в заказе --------------
        public async Task<OperationResult<OrderReceipt>> GetPriseInfoByOrderIdAsync(int orderId)
        {
            return await _orderRepository.GetPriseInfoByOrderIdAsync(orderId);
        }

        public async Task<OperationResult<OrderProduct>> RemoveProductFromOrderAsync(int orderId, int productId)
        {
            return await _orderRepository.RemoveProductFromOrderAsync(orderId, productId);
        }
    }
}
