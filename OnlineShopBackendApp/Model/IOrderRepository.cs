using Azure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Database;

namespace OnlineShopBackendApp.Model
{
    public interface IOrderRepository
    {
        Task<OperationResult<Order>> CreateOrderAsync(Order order);
        Task<OperationResult<OrderProduct>> AddProductToOrderAsync(int orderId, int productId, int quantity);
        Task<OperationResult<DbProduct>> RemoveProductAsync(int productId);
        Task<OperationResult<Order>> CompleteAsync(int orderId);
        //Task<OperationResult<DbProduct>> GetProductByIdAsync(int orderProductId,int productId);
        Task<OperationResult<List<Order>>> GetOrdersAsync();
        Task<OperationResult<List<Order>>> GetOrdersByClientIdAsync(int clientId);
        Task<OperationResult<Order>> UpdateByOrderIdAsync(Order order);
       // Task<OperationResult<OrderProduct>> GetOrderProductById(int opId);
        Task<OperationResult<Order>> GetOrderByIdAsync(int orderId);
        Task<OperationResult<OrderReceipt>> GetPriseInfoByOrderIdAsync(int orderId);
        Task<OperationResult<OrderProduct>> RemoveProductFromOrderAsync(int orderId ,int productId);
    }
}
