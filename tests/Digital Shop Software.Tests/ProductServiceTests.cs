using Digital_Shop_Software.Data.Repositories;
using Digital_Shop_Software.Services;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public void AddProduct_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
                ProductRepository productRepository = new ProductRepository();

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

                using (var connection =
                    Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "INSERT INTO Supplier " +
                        "(SupplierName, Description, Email, PhoneNumber, Representative) " +
                        "VALUES ('Test Supplier', 'Test Description', 'supplier@example.com', '07111111111', 'Test Rep');",
                        connection);

                    command.ExecuteNonQuery();
                }

                TestLogger<ProductService> logger =
                    new TestLogger<ProductService>();

                ProductService productService = new ProductService(
                    productRepository,
                    userRepository,
                    logger);

                productService.AddProduct(
                    "Test Product",
                    "Test Category",
                    "Test Description",
                    10.50m,
                    15.99m,
                    20,
                    0,
                    0,
                    20260921,
                    "Test Supplier",
                    "testuser");

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains("Test Product") &&
                    entry.Message.Contains("testuser"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddProduct_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Digital_Shop_Software.Data.Database.Configure(
                    $"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<ProductService> logger =
                    new TestLogger<ProductService>();

                ProductService productService = new ProductService(
                    new ProductRepository(),
                    new UserRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    productService.AddProduct(
                        "Test Product",
                        "Test Category",
                        "Test Description",
                        10.50m,
                        15.99m,
                        20,
                        0,
                        0,
                        20260921,
                        "Test Supplier",
                        "testuser"));

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to add product") &&
                    entry.Message.Contains("Test Product") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void GetProducts_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Digital_Shop_Software.Data.Database.Configure(
                    $"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<ProductService> logger =
                    new TestLogger<ProductService>();

                ProductService productService = new ProductService(
                    new ProductRepository(),
                    new UserRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    productService.GetProducts());

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to retrieve products") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
