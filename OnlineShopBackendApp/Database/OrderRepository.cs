using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Model;
using System.Collections.Generic;

namespace OnlineShopBackendApp.Database
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        //-------------------------- создать заказ  --------------------------
        public async Task<OperationResult<Order>> CreateOrderAsync(Order order)
        {
            var client = await _context.Set<Client>()
                                       .Include(c => c.Orders) // Загружаем заказы клиента
                                       .FirstOrDefaultAsync(c => c.Id == order.ClientId);

            if (client == null)
            {
                return OperationResult<Order>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.ClientNotFound, order.ClientId), ErrorMessages.ClientNotFound);
            }

            // Проверка на наличие незавершенных заказов через запрос к базе данных
            var hasIncompleteOrders = await _context.Set<Order>()
                                                    .AnyAsync(o => o.ClientId == order.ClientId && !o.IsCompleted);

            if (hasIncompleteOrders)
            {
                return OperationResult<Order>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.IncompleteOrders, order.ClientId), ErrorMessages.IncompleteOrders);
            }

            // Добавляем заказ и сохраняем изменения асинхронно
            await _context.AddAsync(order);
            await _context.SaveChangesAsync();

            return OperationResult<Order>.SuccessResult(order);
        }


        //-------------------------- добавить продукт --------------------------
        public async Task<OperationResult<OrderProduct>> AddProductToOrderAsync(int orderId, int productId, int quantity)
        {

            var order = await _context.Set<Order>().FindAsync(orderId);
            if (order == null)
            {
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderNotFound, orderId), ErrorMessages.OrderNotFound);
            }
            if (order.IsCompleted)
            {
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderIsCompleted, orderId), ErrorMessages.OrderIsCompleted);
            }
            var product = await _context.Set<DbProduct>().FindAsync(productId);

            if (product == null)
            {
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.ProductNotFound, productId), ErrorMessages.ProductNotFound);
            }

            if (product.Quantity == 0 && product.Quantity < quantity)
            {
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OutOfStock, productId), ErrorMessages.OutOfStock);
            }           
            var orderProduct = await _context.Set<OrderProduct>().FirstOrDefaultAsync(op => op.OrderId == orderId && op.ProductId == productId);

            if (orderProduct == null)
            {
                // Создание новой записи OrderProduct
                await _context.AddAsync(new OrderProduct
                {
                    ProductId = productId,
                    OrderId = orderId,
                    Quantity = quantity,
                });
            }
            else
            {
                // Увеличение количества товара               
                orderProduct.Quantity += quantity;
            }

            product.Quantity -= quantity;
            await _context.SaveChangesAsync();
            return OperationResult<OrderProduct>.SuccessResult(orderProduct!);
        }

     
        //-------------------------- закрыть заказ --------------------------
        public async Task<OperationResult<Order>> CompleteAsync(int orderId)
        {
            var order = await _context.Set<Order>().FindAsync(orderId);
            if (order == null)
            {
                return OperationResult<Order>.ErrorResult($"No found oredr whith id {orderId}");
            }

            if (order.IsCompleted)
            {
                return OperationResult<Order>.ErrorResult("Order is already completed.");
            }
            order.IsCompleted = true;
            await _context.SaveChangesAsync();
            return OperationResult<Order>.SuccessResult(order);
        }

        //------------------------------------ получить заказы по id заказа (вместе с товарами)-----------------------
        public async Task<OperationResult<Order>> GetOrderByIdAsync(int orderId)
        {
            try
            {
            var order = await _context.Orders
         .Include(o => o.OrderProducts!) // Подгрузка связанных товаров
             .ThenInclude(op => op.Product) // Если необходимо, подгружаем сами товары из OrderProduct
         .FirstOrDefaultAsync(o => o.Id == orderId);
                if (order == null)
                {
                    return OperationResult<Order>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderNotFound, orderId), ErrorMessages.OrderNotFound);
                }
            return OperationResult<Order>.SuccessResult(order);
            }
            catch(Exception ex)
            {
                return OperationResult<Order>.ErrorResult(ex.Message);
            }
           

        }

        //-------------------------- получить заказы по id клиента --------------------------------
        public async Task<OperationResult<List<Order>>> GetOrdersByClientIdAsync(int clientId)
        {
            var client = await _context.Set<Client>().FindAsync(clientId);
            if (client == null)
            {
                return OperationResult<List<Order>>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.ClientNotFound, clientId), ErrorMessages.ClientNotFound);
            }

            var orders = await _context.Set<Order>().Include(o => o.OrderProducts!).ThenInclude(op => op.Product)
                                       .Where(o => o.ClientId == clientId)
                                      .ToListAsync();


            return OperationResult<List<Order>>.SuccessResult(orders);
        }

        //-------------------- получить информацию о стоимости товаров в заказе --------------
        public async Task<OperationResult<OrderReceipt>> GetPriseInfoByOrderIdAsync(int orderId)
        {
            var order = await _context.Orders
        .Include(o => o.OrderProducts!) // Загружаем информацию о продуктах в заказе
        .ThenInclude(op => op.Product) // Загружаем информацию о каждом продукте
        .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return OperationResult<OrderReceipt>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderNotFound, orderId));
            }

            // Подсчёт стоимости каждого товара
            var orderDetails = order.OrderProducts!.Select(op => new
            {
                ProductTitle = op.Product!.Title,
                Quantity = op.Quantity,
                UnitPrice = op.Product.Price,
                TotalPrice = op.Quantity * op.Product.Price // Стоимость каждого товара
            }).ToList();

            // Общая стоимость заказа
            decimal totalOrderPrice = orderDetails.Sum(od => od.TotalPrice);

            // Создание объекта результата
            var receipt = new OrderReceipt
            {
                OrderId = order.Id,
                OrderDate = order.CreationDate,
                ClientId = order.ClientId,
                Items = orderDetails.Select(od => new OrderItem
                {
                    ProductTitle = od.ProductTitle,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    TotalPrice = od.TotalPrice
                }).ToList(),
                TotalOrderPrice = totalOrderPrice
            };

            return OperationResult<OrderReceipt>.SuccessResult(receipt);
        }

        //-------------------------- получить все заказы  --------------------------
        public async Task<OperationResult<List<Order>>> GetOrdersAsync()
        {
            var orders = await _context.Set<Order>().Include(o => o.OrderProducts!).ThenInclude(op => op.Product).ToListAsync();
            if (orders.Count == 0)
            {
                return OperationResult<List<Order>>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.NoOrders), ErrorMessages.NoOrders);
            }
            return OperationResult<List<Order>>.SuccessResult(orders);
        }

        //-------------------------- Редактировать заказы по id --------------------------
        public async Task<OperationResult<Order>> UpdateByOrderIdAsync(Order order)
        {
            var orderToReduct = await _context.Set<Order>().FindAsync(order.Id);
            if (orderToReduct == null)
            {
                return OperationResult<Order>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderNotFound, order.Id), ErrorMessages.OrderNotFound);
            }
            // Обновляем свойства напрямую
            _context.Entry(orderToReduct).CurrentValues.SetValues(order); // Копирует все значения из 'order' в 'orderToReduct'
            await _context.SaveChangesAsync();
            return OperationResult<Order>.SuccessResult(order);
        }

        //-------------------------- удалить продукт по id из базы --------------------------
        public async Task<OperationResult<DbProduct>> RemoveProductAsync(int productId)
        {
            var product = await _context.Set<DbProduct>().FindAsync(productId);
            if (product == null)
            {
                return OperationResult<DbProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.ProductNotFound, productId), ErrorMessages.ProductNotFound);
            }
            _context.Set<DbProduct>().Remove(product);
            await _context.SaveChangesAsync();
            return OperationResult<DbProduct>.NoContent();
        }
        //удалить товар, заданный по id из заказа, при этом увеличить кол-во товаров в таблице товаров 
        public async Task<OperationResult<OrderProduct>> RemoveProductFromOrderAsync(int orderId, int productId)
        {
            var order = await _context.Set<Order>().FindAsync(orderId);
            if(order != null)
            {
                if (order.IsCompleted)
                {
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderIsCompleted));
                }

            }
            else
            {
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.ClientNotFound));
            }
            try
            {                
                var orderProduct = _context.OrderProducts.FirstOrDefault(op => op.OrderId == orderId && op.ProductId == productId);

                if (orderProduct != null)
                {
                    var quantity = orderProduct.Quantity;
                    _context.OrderProducts.Remove(orderProduct);
                    var product = await _context.Set<DbProduct>().FindAsync(productId);
                    product!.Quantity += quantity;
                    await _context.SaveChangesAsync();
                    return OperationResult<OrderProduct>.NoContent();
                }
                return OperationResult<OrderProduct>.ErrorResult(ErrorMessageHelper.GetErrorMessage(ErrorMessages.OrderProductNotFound));
            }
            catch (DbUpdateException dbEx)
            {
                // Логирование и специфичная обработка для ошибок базы данных
                return OperationResult<OrderProduct>.ErrorResult($"Database error: {dbEx.Message}");
            }
            catch (InvalidOperationException invEx)
            {
                // Обработка ошибок, связанных с некорректными операциями
                return OperationResult<OrderProduct>.ErrorResult($"Operation error: {invEx.Message}");
            }
            catch (Exception ex)
            {
                // Общая обработка других ошибок
                return OperationResult<OrderProduct>.ErrorResult($"Error: {ex.Message}");
            }
        }
    }
}
