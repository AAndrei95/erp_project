using Digital_Shop_Software.Data.Repositories;
using Microsoft.Extensions.Logging;

namespace Digital_Shop_Software.Services
{
    public class OrderService
    {
        private readonly OrderRepository orderRepository;
        private readonly ILogger<OrderService> logger;

        public OrderService() : this(
            new OrderRepository(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<OrderService>.Instance)
        {
        }

        internal OrderService(
            OrderRepository orderRepository,
            ILogger<OrderService> logger)
        {
            this.orderRepository = orderRepository;
            this.logger = logger;
        }

        public List<Dictionary<string, object>> GetClientOrders()
        {
            try
            {
                return orderRepository.GetClientOrders();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve customer orders");
                throw;
            }
        }

        public List<Dictionary<string, object>> GetPurchaseOrders()
        {
            try
            {
                return orderRepository.GetPurchaseOrders();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve purchase orders");
                throw;
            }
        }

        public void AddCustomerOrder(
            int orderQty,
            int clientId,
            int productId,
            decimal value)
        {
            try
            {
                orderRepository.AddCustomerOrder(
                    orderQty, clientId, productId, value);

                logger.LogInformation(
                    "Customer order added successfully for client {ClientId}, product {ProductId}",
                    clientId, productId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to add customer order for client {ClientId}",
                    clientId);
                throw;
            }
        }

        public void CreateCustomerOrder(
            int orderQty,
            int clientId,
            int productId,
            decimal value,
            int lastOrder,
            int newProductQuantity)
        {
            try
            {
                orderRepository.CreateCustomerOrder(
                    orderQty,
                    clientId,
                    productId,
                    value,
                    lastOrder,
                    newProductQuantity);

                logger.LogInformation(
                    "Customer order created successfully for client {ClientId}, product {ProductId}",
                    clientId,
                    productId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to create customer order for client {ClientId}, product {ProductId}",
                    clientId,
                    productId);

                throw;
            }
        }

        public void UpdateClientLastOrder(int clientId, int lastOrder)
        {
            try
            {
                orderRepository.UpdateClientLastOrder(clientId, lastOrder);

                logger.LogInformation(
                    "Last order date updated for client {ClientId}", clientId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to update last order date for client {ClientId}",
                    clientId);
                throw;
            }
        }

        public void UpdateProductQuantity(int productId, int quantity)
        {
            try
            {
                orderRepository.UpdateProductQuantity(productId, quantity);

                logger.LogInformation(
                    "Product {ProductId} quantity updated to {Quantity}",
                    productId, quantity);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to update quantity for product {ProductId}",
                    productId);
                throw;
            }
        }

        public void RemoveCustomerOrder(int orderId)
        {
            try
            {
                orderRepository.RemoveCustomerOrder(orderId);

                logger.LogInformation(
                    "Customer order {OrderId} removed successfully", orderId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to remove customer order {OrderId}", orderId);
                throw;
            }
        }

        public void ModifyCustomerOrder(
            int orderId,
            int orderQty,
            int clientId,
            decimal value)
        {
            try
            {
                orderRepository.ModifyCustomerOrder(
                    orderId, orderQty, clientId, value);

                logger.LogInformation(
                    "Customer order {OrderId} modified successfully", orderId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to modify customer order {OrderId}", orderId);
                throw;
            }
        }

        public void AddPurchaseOrder(
            int poNumber,
            int poDate,
            int qty,
            decimal poValue,
            int productId,
            int tbdDate)
        {
            try
            {
                orderRepository.AddPurchaseOrder(
                    poNumber, poDate, qty, poValue, productId, tbdDate);

                logger.LogInformation(
                    "Purchase order {PONumber} added successfully", poNumber);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to add purchase order {PONumber}", poNumber);
                throw;
            }
        }

        public void UpdateProductStock(
            int productId,
            int quantity,
            int onOrder,
            int onOrderQty,
            int deliveryDate)
        {
            try
            {
                orderRepository.UpdateProductStock(
                    productId, quantity, onOrder, onOrderQty, deliveryDate);

                logger.LogInformation(
                    "Stock updated for product {ProductId}", productId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to update stock for product {ProductId}",
                    productId);
                throw;
            }
        }

        public void CreatePurchaseOrder(
            int poNumber,
            int poDate,
            int qty,
            decimal poValue,
            int productId,
            int tbdDate,
            int newQuantity,
            int onOrder,
            int onOrderQty,
            int deliveryDate)
        {
            try
            {
                orderRepository.CreatePurchaseOrder(
                    poNumber,
                    poDate,
                    qty,
                    poValue,
                    productId,
                    tbdDate,
                    newQuantity,
                    onOrder,
                    onOrderQty,
                    deliveryDate);

                logger.LogInformation(
                    "Purchase order {PONumber} created successfully for product {ProductId}",
                    poNumber,
                    productId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to create purchase order {PONumber} for product {ProductId}",
                    poNumber,
                    productId);

                throw;
            }
        }

        public int GetNextPONumber()
        {
            try
            {
                return orderRepository.GetNextPONumber();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve next purchase order number");
                throw;
            }
        }

        public void RemovePurchaseOrder(int poId)
        {
            try
            {
                orderRepository.RemovePurchaseOrder(poId);

                logger.LogInformation(
                    "Purchase order {POId} removed successfully", poId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to remove purchase order {POId}", poId);
                throw;
            }
        }

        public void ModifyPurchaseOrder(
            int poId,
            int poDate,
            int qty,
            decimal poValue,
            int tbdDate)
        {
            try
            {
                orderRepository.ModifyPurchaseOrder(
                    poId, poDate, qty, poValue, tbdDate);

                logger.LogInformation(
                    "Purchase order {POId} modified successfully", poId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex, "Failed to modify purchase order {POId}", poId);
                throw;
            }
        }
    }
}
