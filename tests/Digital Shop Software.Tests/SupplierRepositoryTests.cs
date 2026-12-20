
using Digital_Shop_Software.Data.Repositories;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class SupplierRepositoryTests
    {
        [Fact]
        public void AddSupplier_ShouldAllowSupplierToBeRetrieved()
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

                Assert.Single(suppliers);
                Assert.Equal("Test Supplier", suppliers[0]["SupplierName"].ToString());
                Assert.Equal("Test Description", suppliers[0]["Description"].ToString());
                Assert.Equal("supplier@example.com", suppliers[0]["Email"].ToString());
                Assert.Equal("07123456789", suppliers[0]["PhoneNumber"].ToString());
                Assert.Equal("John Smith", suppliers[0]["Representative"].ToString());
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void ModifySupplier_ShouldUpdateSupplierDetails()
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "SELECT SupplierId FROM Supplier WHERE SupplierName = 'Original Supplier';",
                        connection);

                    supplierId = Convert.ToInt32(command.ExecuteScalar());
                }

                supplierRepository.ModifySupplier(
                    supplierId,
                    "Updated Supplier",
                    "Updated Description",
                    "updated@example.com",
                    "07222222222",
                    "Updated Representative");

                List<Dictionary<string, object>> suppliers =
                    supplierRepository.GetSuppliers();

                Assert.Single(suppliers);
                Assert.Equal("Updated Supplier", suppliers[0]["SupplierName"].ToString());
                Assert.Equal("Updated Description", suppliers[0]["Description"].ToString());
                Assert.Equal("updated@example.com", suppliers[0]["Email"].ToString());
                Assert.Equal("07222222222", suppliers[0]["PhoneNumber"].ToString());
                Assert.Equal("Updated Representative", suppliers[0]["Representative"].ToString());
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void RemoveSupplier_ShouldRemoveSupplier()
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

                List<Dictionary<string, object>> suppliersBefore =
                    supplierRepository.GetSuppliers();

                Assert.Single(suppliersBefore);

                int supplierId = Convert.ToInt32(suppliersBefore[0]["SupplierId"]);

                supplierRepository.RemoveSupplier(supplierId);

                List<Dictionary<string, object>> suppliersAfter =
                    supplierRepository.GetSuppliers();

                Assert.Empty(suppliersAfter);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void GetSupplierNames_ShouldReturnAllSupplierNames()
        {
            TestDatabase.Initialize();

            try
            {
                SupplierRepository supplierRepository = new SupplierRepository();

                supplierRepository.AddSupplier(
                    "Supplier A",
                    "Description A",
                    "a@example.com",
                    "07111111111",
                    "Representative A");

                supplierRepository.AddSupplier(
                    "Supplier B",
                    "Description B",
                    "b@example.com",
                    "07222222222",
                    "Representative B");

                List<string> supplierNames = supplierRepository.GetSupplierNames();

                Assert.Equal(2, supplierNames.Count);
                Assert.Contains("Supplier A", supplierNames);
                Assert.Contains("Supplier B", supplierNames);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
