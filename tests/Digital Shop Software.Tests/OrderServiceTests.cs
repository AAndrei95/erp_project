using Digital_Shop_Software.Data;
using Digital_Shop_Software.Data.Repositories;
using Digital_Shop_Software.Services;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public void GetClientOrders_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Database.Configure($"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<OrderService> logger =
                    new TestLogger<OrderService>();

                OrderService orderService = new OrderService(
                    new OrderRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    orderService.GetClientOrders());

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to retrieve customer orders") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddCustomerOrder_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
                CustomerRepository customerRepository = new CustomerRepository();
                ProductRepository productRepository = new ProductRepository();
                OrderRepository orderRepository = new OrderRepository();

                userRepository.AddUser(
                    "Admin",
                    "testuser",
                    "TestPasswordHash",
                    "20000101",
                    "M",
                    "test@example.com",
                    "01234567890",
                    "What is your favourite colour?",
                    "Blue");

                int userId = userRepository.GetUserId("testuser");

                customerRepository.AddCustomer(
                    "customer@example.com",
                    "07123456789",
                    20260101,
                    0,
                    0,
                    userId);

                int clientId = customerRepository.GetClientIds()[0];

                int supplierId;

                using (var connection = Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "INSERT INTO Supplier (SupplierName) VALUES ('Test Supplier');",
                        connection);

                    command.ExecuteNonQuery();

                    using var idCommand = new System.Data.SQLite.SQLiteCommand(
                        "SELECT SupplierId FROM Supplier WHERE SupplierName = 'Test Supplier';",
                        connection);

                    supplierId = Convert.ToInt32(idCommand.ExecuteScalar());
                }

                productRepository.AddProduct(
                    "Test Product",
                    "Test Category",
                    "Test Description",
                    10.00m,
                    15.00m,
                    20,
                    0,
                    0,
                    20260921,
                    supplierId,
                    userId);

                int productId = productRepository.GetProductIds()[0];

                TestLogger<OrderService> logger =
                    new TestLogger<OrderService>();

                OrderService orderService = new OrderService(
                    orderRepository,
                    logger);

                orderService.AddCustomerOrder(
                    5,
                    clientId,
                    productId,
                    75.00m);

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains(
                        $"Customer order added successfully for client {clientId}, product {productId}"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddCustomerOrder_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Database.Configure($"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<OrderService> logger =
                    new TestLogger<OrderService>();

                OrderService orderService = new OrderService(
                    new OrderRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    orderService.AddCustomerOrder(
                        5,
                        1,
                        1,
                        75.00m));

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to add customer order") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
