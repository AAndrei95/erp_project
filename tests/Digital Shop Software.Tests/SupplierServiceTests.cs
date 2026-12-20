using Digital_Shop_Software.Data;
using Digital_Shop_Software.Data.Repositories;
using Digital_Shop_Software.Services;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class SupplierServiceTests
    {
        [Fact]
        public void AddSupplier_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                TestLogger<SupplierService> logger =
                    new TestLogger<SupplierService>();

                SupplierService supplierService = new SupplierService(
                    new SupplierRepository(),
                    logger);

                supplierService.AddSupplier(
                    "Test Supplier",
                    "Test Description",
                    "supplier@example.com",
                    "07123456789",
                    "John Smith");

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains("Supplier Test Supplier added successfully"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void RemoveSupplier_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                SupplierRepository supplierRepository = new SupplierRepository();

                supplierRepository.AddSupplier(
                    "Test Supplier",
                    "Test Description",
                    "supplier@example.com",
                    "07123456789",
                    "John Smith");

                List<Dictionary<string, object>> suppliers =
                    supplierRepository.GetSuppliers();

                int supplierId = Convert.ToInt32(suppliers[0]["SupplierId"]);

                TestLogger<SupplierService> logger =
                    new TestLogger<SupplierService>();

                SupplierService supplierService = new SupplierService(
                    supplierRepository,
                    logger);

                supplierService.RemoveSupplier(supplierId);

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains("Supplier " + supplierId + " removed successfully"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void ModifySupplier_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                SupplierRepository supplierRepository = new SupplierRepository();

                supplierRepository.AddSupplier(
                    "Original Supplier",
                    "Original Description",
                    "original@example.com",
                    "07111111111",
                    "Original Representative");

                List<Dictionary<string, object>> suppliers =
                    supplierRepository.GetSuppliers();

                int supplierId = Convert.ToInt32(suppliers[0]["SupplierId"]);

                TestLogger<SupplierService> logger =
                    new TestLogger<SupplierService>();

                SupplierService supplierService = new SupplierService(
                    supplierRepository,
                    logger);

                supplierService.ModifySupplier(
                    supplierId,
                    "Updated Supplier",
                    "Updated Description",
                    "updated@example.com",
                    "07222222222",
                    "Updated Representative");

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains("Supplier " + supplierId + " modified successfully"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddSupplier_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Database.Configure($"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<SupplierService> logger =
                    new TestLogger<SupplierService>();

                SupplierService supplierService = new SupplierService(
                    new SupplierRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    supplierService.AddSupplier(
                        "Test Supplier",
                        "Test Description",
                        "supplier@example.com",
                        "07123456789",
                        "John Smith"));

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to add supplier") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void GetSuppliers_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Database.Configure($"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<SupplierService> logger =
                    new TestLogger<SupplierService>();

                SupplierService supplierService = new SupplierService(
                    new SupplierRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    supplierService.GetSuppliers());

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == LogLevel.Error &&
                    entry.Message.Contains("Failed to retrieve suppliers") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
