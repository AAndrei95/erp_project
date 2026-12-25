using Digital_Shop_Software.Data.Repositories;
using Xunit;
using System.Data.SQLite;

namespace Digital_Shop_Software.Tests
{
    public class OrderRepositoryTests
    {
        [Fact]
        public void AddCustomerOrder_ShouldAllowOrderToBeRetrieved()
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

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddCustomerOrder(
                    5,
                    clientId,
                    productId,
                    75.00m);

                List<Dictionary<string, object>> orders =
                    orderRepository.GetClientOrders();

                Assert.Single(orders);

                Assert.Equal(clientId, Convert.ToInt32(orders[0]["ClientId"]));
                Assert.Equal("customer@example.com", orders[0]["Email"].ToString());
                Assert.Equal("Test Product", orders[0]["Name"].ToString());
                Assert.Equal(5, Convert.ToInt32(orders[0]["OrderQty"]));
                Assert.Equal(75.00, Convert.ToDouble(orders[0]["Value"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void ModifyCustomerOrder_ShouldUpdateOrderDetails()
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

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddCustomerOrder(2, clientId, productId, 30.00m);

                int orderId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "SELECT Id FROM \"Client Orders\";",
                        connection);

                    orderId = Convert.ToInt32(command.ExecuteScalar());
                }

                orderRepository.ModifyCustomerOrder(
                    orderId,
                    5,
                    clientId,
                    75.00m);

                List<Dictionary<string, object>> orders =
                    orderRepository.GetClientOrders();

                Assert.Single(orders);
                Assert.Equal(5, Convert.ToInt32(orders[0]["OrderQty"]));
                Assert.Equal(75.00, Convert.ToDouble(orders[0]["Value"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void RemoveCustomerOrder_ShouldRemoveOrder()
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

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddCustomerOrder(2, clientId, productId, 30.00m);

                int orderId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "SELECT Id FROM \"Client Orders\";",
                        connection);

                    orderId = Convert.ToInt32(command.ExecuteScalar());
                }

                orderRepository.RemoveCustomerOrder(orderId);

                List<Dictionary<string, object>> orders =
                    orderRepository.GetClientOrders();

                Assert.Empty(orders);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void UpdateClientLastOrder_ShouldUpdateLastOrderDate()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
                CustomerRepository customerRepository = new CustomerRepository();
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

                orderRepository.UpdateClientLastOrder(clientId, 20261220);

                using var connection = Digital_Shop_Software.Data.Database.CreateConnection();
                connection.Open();

                using var command = new System.Data.SQLite.SQLiteCommand(
                    "SELECT LastOrder FROM Client WHERE ClientId = @clientId;",
                    connection);

                command.Parameters.AddWithValue("@clientId", clientId);

                int lastOrder = Convert.ToInt32(command.ExecuteScalar());

                Assert.Equal(20261220, lastOrder);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void UpdateProductQuantity_ShouldUpdateProductQuantity()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.UpdateProductQuantity(productId, 15);

                Dictionary<string, object>? product =
                    productRepository.GetProductById(productId);

                Assert.NotNull(product);
                Assert.Equal(15, Convert.ToInt32(product["Qty"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void GetPurchaseOrders_ShouldReturnPurchaseOrdersWithProductDetails()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddPurchaseOrder(
                    1001,
                    20261220,
                    10,
                    100.00m,
                    productId,
                    20270110);

                List<Dictionary<string, object>> orders =
                    orderRepository.GetPurchaseOrders();

                Assert.Single(orders);

                Assert.Equal(1001, Convert.ToInt32(orders[0]["PONumber"]));
                Assert.Equal(20261220, Convert.ToInt32(orders[0]["PODate"]));
                Assert.Equal("Test Product", orders[0]["Name"].ToString());
                Assert.Equal(10, Convert.ToInt32(orders[0]["Qty"]));
                Assert.Equal(10.00, Convert.ToDouble(orders[0]["SupplierPrice"]));
                Assert.Equal(100.00, Convert.ToDouble(orders[0]["POValue"]));
                Assert.Equal(20270110, Convert.ToInt32(orders[0]["TBDDate"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddPurchaseOrder_ShouldInsertPurchaseOrder()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddPurchaseOrder(
                    1001,
                    20261220,
                    10,
                    100.00m,
                    productId,
                    20270110);

                using var connection2 = Digital_Shop_Software.Data.Database.CreateConnection();
                connection2.Open();

                using var command2 = new System.Data.SQLite.SQLiteCommand(
                    "SELECT PONumber, PODate, Qty, POValue, fk_ProductId, TBDDate " +
                    "FROM \"Purchase Orders\";",
                    connection2);

                using var reader = command2.ExecuteReader();

                Assert.True(reader.Read());

                Assert.Equal(1001, Convert.ToInt32(reader["PONumber"]));
                Assert.Equal(20261220, Convert.ToInt32(reader["PODate"]));
                Assert.Equal(10, Convert.ToInt32(reader["Qty"]));
                Assert.Equal(100.00, Convert.ToDouble(reader["POValue"]));
                Assert.Equal(productId, Convert.ToInt32(reader["fk_ProductId"]));
                Assert.Equal(20270110, Convert.ToInt32(reader["TBDDate"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void ModifyPurchaseOrder_ShouldUpdatePurchaseOrderDetails()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddPurchaseOrder(
                    1001,
                    20261220,
                    10,
                    100.00m,
                    productId,
                    20270110);

                int poId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "SELECT POId FROM \"Purchase Orders\";",
                        connection);

                    poId = Convert.ToInt32(command.ExecuteScalar());
                }

                orderRepository.ModifyPurchaseOrder(
                    poId,
                    20261221,
                    15,
                    150.00m,
                    20270115);

                using var connection2 = Digital_Shop_Software.Data.Database.CreateConnection();
                connection2.Open();

                using var command2 = new System.Data.SQLite.SQLiteCommand(
                    "SELECT PODate, Qty, POValue, TBDDate " +
                    "FROM \"Purchase Orders\" WHERE POId = @poId;",
                    connection2);

                command2.Parameters.AddWithValue("@poId", poId);

                using var reader = command2.ExecuteReader();

                Assert.True(reader.Read());

                Assert.Equal(20261221, Convert.ToInt32(reader["PODate"]));
                Assert.Equal(15, Convert.ToInt32(reader["Qty"]));
                Assert.Equal(150.00, Convert.ToDouble(reader["POValue"]));
                Assert.Equal(20270115, Convert.ToInt32(reader["TBDDate"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void RemovePurchaseOrder_ShouldRemovePurchaseOrder()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.AddPurchaseOrder(
                    1001,
                    20261220,
                    10,
                    100.00m,
                    productId,
                    20270110);

                int poId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "SELECT POId FROM \"Purchase Orders\";",
                        connection);

                    poId = Convert.ToInt32(command.ExecuteScalar());
                }

                orderRepository.RemovePurchaseOrder(poId);

                using var connection2 = Digital_Shop_Software.Data.Database.CreateConnection();
                connection2.Open();

                using var command2 = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM \"Purchase Orders\";",
                    connection2);

                int count = Convert.ToInt32(command2.ExecuteScalar());

                Assert.Equal(0, count);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void GetNextPONumber_ShouldReturnNextAvailableNumber()
        {
            TestDatabase.Initialize();

            try
            {
                OrderRepository orderRepository = new OrderRepository();

                // An empty database should start at PO number 1.
                Assert.Equal(1, orderRepository.GetNextPONumber());

                // Insert purchase orders with non-sequential numbers.
                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        """
                        INSERT INTO "Purchase Orders" (PONumber)
                        VALUES (1001), (1003), (1002);
                        """,
                        connection);

                    command.ExecuteNonQuery();
                }

                // The next number should be the highest existing number + 1.
                Assert.Equal(1004, orderRepository.GetNextPONumber());
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void UpdateProductStock_ShouldUpdateAllStockFields()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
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

                int supplierId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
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

                orderRepository.UpdateProductStock(
                    productId,
                    30,
                    1,
                    15,
                    20270115);

                using var connection2 = Digital_Shop_Software.Data.Database.CreateConnection();
                connection2.Open();

                using var command2 = new System.Data.SQLite.SQLiteCommand(
                    """
                    SELECT Qty, OnOrder, OnOrderQty, DeliveryDate
                    FROM Product
                    WHERE ProductId = @productId;
                    """,
                    connection2);

                command2.Parameters.AddWithValue("@productId", productId);

                using var reader = command2.ExecuteReader();

                Assert.True(reader.Read());

                Assert.Equal(30, Convert.ToInt32(reader["Qty"]));
                Assert.Equal(1, Convert.ToInt32(reader["OnOrder"]));
                Assert.Equal(15, Convert.ToInt32(reader["OnOrderQty"]));
                Assert.Equal(20270115, Convert.ToInt32(reader["DeliveryDate"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void CreateCustomerOrder_ShouldUpdateOrderCustomerAndProduct()
        {
            TestDatabase.Initialize();

            try
            {
                OrderRepository orderRepository = new OrderRepository();

                int clientId;
                int productId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        """
                        INSERT INTO Client (LastOrder) VALUES (0);
                        INSERT INTO Product (Qty) VALUES (20);
                        SELECT last_insert_rowid();
                        """,
                        connection);

                    // Insert the customer and product separately to obtain their IDs.
                    command.CommandText = "INSERT INTO Client (LastOrder) VALUES (0);";
                    command.ExecuteNonQuery();

                    command.CommandText = "SELECT last_insert_rowid();";
                    clientId = Convert.ToInt32(command.ExecuteScalar());

                    command.CommandText = "INSERT INTO Product (Qty) VALUES (20);";
                    command.ExecuteNonQuery();

                    command.CommandText = "SELECT last_insert_rowid();";
                    productId = Convert.ToInt32(command.ExecuteScalar());
                }

                orderRepository.CreateCustomerOrder(
                    5, clientId, productId, 75.00m, 20261220, 15);

                using var verifyConnection = Digital_Shop_Software.Data.Database.CreateConnection();
                verifyConnection.Open();

                using var orderCommand = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM \"Client Orders\";",
                    verifyConnection);

                using var clientCommand = new System.Data.SQLite.SQLiteCommand(
                    "SELECT LastOrder FROM Client WHERE ClientId = @id;",
                    verifyConnection);

                clientCommand.Parameters.AddWithValue("@id", clientId);

                using var productCommand = new System.Data.SQLite.SQLiteCommand(
                    "SELECT Qty FROM Product WHERE ProductId = @id;",
                    verifyConnection);

                productCommand.Parameters.AddWithValue("@id", productId);

                Assert.Equal(1, Convert.ToInt32(orderCommand.ExecuteScalar()));
                Assert.Equal(20261220, Convert.ToInt32(clientCommand.ExecuteScalar()));
                Assert.Equal(15, Convert.ToInt32(productCommand.ExecuteScalar()));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void CreateCustomerOrder_ShouldRollbackWhenProductDoesNotExist()
        {
            TestDatabase.Initialize();

            try
            {
                OrderRepository orderRepository = new OrderRepository();

                int clientId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "INSERT INTO Client (LastOrder) VALUES (0);",
                        connection);

                    command.ExecuteNonQuery();

                    using var idCommand = new System.Data.SQLite.SQLiteCommand(
                        "SELECT last_insert_rowid();",
                        connection);

                    clientId = Convert.ToInt32(idCommand.ExecuteScalar());
                }

                Assert.Throws<SQLiteException>(() =>
                    orderRepository.CreateCustomerOrder(
                        5, clientId, 9999, 75.00m, 20261220, 15));

                using var verifyConnection = Digital_Shop_Software.Data.Database.CreateConnection();
                verifyConnection.Open();

                using var orderCommand = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM \"Client Orders\";",
                    verifyConnection);

                using var clientCommand = new System.Data.SQLite.SQLiteCommand(
                    "SELECT LastOrder FROM Client WHERE ClientId = @id;",
                    verifyConnection);

                clientCommand.Parameters.AddWithValue("@id", clientId);

                Assert.Equal(0, Convert.ToInt32(orderCommand.ExecuteScalar()));
                Assert.Equal(0, Convert.ToInt32(clientCommand.ExecuteScalar()));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void CreatePurchaseOrder_ShouldUpdatePurchaseOrderAndProduct()
        {
            TestDatabase.Initialize();

            try
            {
                OrderRepository orderRepository = new OrderRepository();
                int productId;

                using (var connection = Digital_Shop_Software.Data.Database.CreateConnection())
                {
                    connection.Open();

                    using var command = new System.Data.SQLite.SQLiteCommand(
                        "INSERT INTO Product (Qty) VALUES (20);",
                        connection);

                    command.ExecuteNonQuery();

                    using var idCommand = new System.Data.SQLite.SQLiteCommand(
                        "SELECT last_insert_rowid();",
                        connection);

                    productId = Convert.ToInt32(idCommand.ExecuteScalar());
                }

                orderRepository.CreatePurchaseOrder(
                    1001,
                    20261220,
                    10,
                    100.00m,
                    productId,
                    20270110,
                    30,
                    1,
                    15,
                    20270110);

                using var verifyConnection = Digital_Shop_Software.Data.Database.CreateConnection();
                verifyConnection.Open();

                using var orderCommand = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM \"Purchase Orders\" WHERE PONumber = 1001;",
                    verifyConnection);

                using var productCommand = new System.Data.SQLite.SQLiteCommand(
                    """
                    SELECT Qty, OnOrder, OnOrderQty, DeliveryDate
                    FROM Product
                    WHERE ProductId = @productId;
                    """,
                    verifyConnection);

                productCommand.Parameters.AddWithValue("@productId", productId);

                using var reader = productCommand.ExecuteReader();

                Assert.Equal(1, Convert.ToInt32(orderCommand.ExecuteScalar()));
                Assert.True(reader.Read());
                Assert.Equal(30, Convert.ToInt32(reader["Qty"]));
                Assert.Equal(1, Convert.ToInt32(reader["OnOrder"]));
                Assert.Equal(15, Convert.ToInt32(reader["OnOrderQty"]));
                Assert.Equal(20270110, Convert.ToInt32(reader["DeliveryDate"]));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void CreatePurchaseOrder_ShouldRollbackWhenProductDoesNotExist()
        {
            TestDatabase.Initialize();

            try
            {
                OrderRepository orderRepository = new OrderRepository();

                Assert.Throws<SQLiteException>(() =>
                    orderRepository.CreatePurchaseOrder(
                        1001,
                        20261220,
                        10,
                        100.00m,
                        9999,
                        20270110,
                        30,
                        1,
                        15,
                        20270110));

                using var connection = Digital_Shop_Software.Data.Database.CreateConnection();
                connection.Open();

                using var command = new System.Data.SQLite.SQLiteCommand(
                    "SELECT COUNT(*) FROM \"Purchase Orders\";",
                    connection);

                Assert.Equal(0, Convert.ToInt32(command.ExecuteScalar()));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void CreatePurchaseOrder_ShouldRejectNonExistentProduct()
        {
            TestDatabase.Initialize();

            try
            {
                using var connection =
                    Digital_Shop_Software.Data.Database.CreateConnection();

                connection.Open();

                using var command = new SQLiteCommand(
                    @"INSERT INTO ""Purchase Orders""
                    (PONumber, PODate, Qty, POValue, fk_ProductId, TBDDate)
                    VALUES (1001, 20261225, 5, 50.00, 999999, 20261230);",
                    connection);

                Assert.Throws<SQLiteException>(() => command.ExecuteNonQuery());
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
