using OnlineShopBackendApp.Database;

namespace OnlineShopBackendApp.Common
{
    public enum ErrorMessages
    {
        ProductNotFound,
        ClientNotFound,
        OrderNotFound,
        OrderProductNotFound,
        OrderIsCompleted,
        OutOfStock,
        NoOrders,
        IncompleteOrders
    }

    public static class ErrorMessageHelper
    {
        public static string GetErrorMessage(ErrorMessages errorMessage, int? id = null)
        {
            return errorMessage switch
            {
                ErrorMessages.ProductNotFound => $"No product found with id {id}",
                ErrorMessages.ClientNotFound => $"No client found with id {id}",
                ErrorMessages.OrderNotFound => $"No order found with id {id}",
                ErrorMessages.OrderProductNotFound => $"No orderProduct found with id {id}",
                ErrorMessages.NoOrders => $"There is no orders",
                ErrorMessages.OutOfStock => $"Product whith id {id} is out of stock",
                ErrorMessages.IncompleteOrders => $"You cannot create a new order: customer with id {id} has incomplete orders",
                ErrorMessages.OrderIsCompleted => $"You can't do this action: order whith id {id} is completed!",
                _ => "Unknown error"
            };
        }     
    }

}
