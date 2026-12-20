using Digital_Shop_Software.Data.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Digital_Shop_Software.Services
{
    public class ProductService
    {
        private readonly ProductRepository productRepository;
        private readonly UserRepository userRepository;
        private readonly ILogger<ProductService> logger;

        public ProductService()
            : this(
                new ProductRepository(),
                new UserRepository(),
                NullLogger<ProductService>.Instance)
        {
        }

        internal ProductService(
            ProductRepository productRepository,
            UserRepository userRepository,
            ILogger<ProductService> logger)
        {
            this.productRepository = productRepository;
            this.userRepository = userRepository;
            this.logger = logger;
        }
        public List<Dictionary<string, object>> GetProducts()
        {
            try
            {
                return productRepository.GetProducts();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve products");
                throw;
            }
        }

        public List<int> GetProductIds()
        {
            try
            {
                return productRepository.GetProductIds();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve product IDs");
                throw;
            }
        }

        public Dictionary<string, object>? GetProductById(int productId)
        {
            try
            {
                return productRepository.GetProductById(productId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Failed to retrieve product with ID {ProductId}",
                    productId);
                throw;
            }
        }

        public List<Dictionary<string, object>> GetSalesReport()
        {
            try
            {
                return productRepository.GetSalesReport();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate sales report");
                throw;
            }
        }

        public List<Dictionary<string, object>> GetTopProductsReport()
        {
            try
            {
                return productRepository.GetTopProductsReport();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate top products report");
                throw;
            }
        }

        public List<Dictionary<string, object>> GetBottomProductsReport()
        {
            try
            {
                return productRepository.GetBottomProductsReport();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to generate bottom products report");
                throw;
            }
        }

        public void AddProduct(
            string name,
            string category,
            string description,
            decimal supplierPrice,
            decimal salePrice,
            int qty,
            int onOrder,
            int onOrderQty,
            int deliveryDate,
            string supplierName,
            string username)
        {
            try
            {
                int supplierId = productRepository.GetSupplierId(supplierName);
                int userId = userRepository.GetUserId(username);

                productRepository.AddProduct(
                    name,
                    category,
                    description,
                    supplierPrice,
                    salePrice,
                    qty,
                    onOrder,
                    onOrderQty,
                    deliveryDate,
                    supplierId,
                    userId);

                logger.LogInformation(
                    "Product {ProductName} added successfully by user {Username}",
                    name,
                    username);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to add product {ProductName}",
                    name);
                throw;
            }
        }

        public void RemoveProduct(int productId)
        {
            try
            {
                productRepository.RemoveProduct(productId);

                logger.LogInformation(
                    "Product {ProductId} removed successfully",
                    productId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to remove product {ProductId}",
                    productId);
                throw;
            }
        }

        public void ModifyProduct(
            int productId,
            string name,
            string category,
            string description,
            decimal supplierPrice,
            decimal salePrice,
            int qty,
            int onOrder,
            int onOrderQty,
            int deliveryDate,
            string username)
        {
            try
            {
                int userId = userRepository.GetUserId(username);

                productRepository.ModifyProduct(
                    productId,
                    name,
                    category,
                    description,
                    supplierPrice,
                    salePrice,
                    qty,
                    onOrder,
                    onOrderQty,
                    deliveryDate,
                    userId);

                logger.LogInformation(
                    "Product {ProductId} modified successfully by user {Username}",
                    productId,
                    username);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to modify product {ProductId}",
                    productId);
                throw;
            }
        }
    }
}
