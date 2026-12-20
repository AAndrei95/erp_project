
using Digital_Shop_Software.Services;
using Digital_Shop_Software.Data.Repositories;
using Digital_Shop_Software.Data;
using Xunit;

namespace Digital_Shop_Software.Tests
{
    public class CustomerServiceTests
    {
        [Fact]
        public void AddCustomer_ShouldAssociateCustomerWithCorrectUser()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();
                CustomerService customerService = new CustomerService();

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

                customerService.AddCustomer(
                    "customer@example.com",
                    "07123456789",
                    20260101,
                    0,
                    0,
                    "testuser");

                List<Dictionary<string, object>> customers =
                    customerService.GetCustomers();

                Assert.Single(customers);

                Assert.Equal(
                    "customer@example.com",
                    customers[0]["Email"].ToString());

                Assert.Equal(
                    "testuser",
                    customers[0]["Username"].ToString());
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddCustomer_ShouldLogInformationWhenSuccessful()
        {
            TestDatabase.Initialize();

            try
            {
                UserRepository userRepository = new UserRepository();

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

                TestLogger<CustomerService> logger = new TestLogger<CustomerService>();

                CustomerService customerService = new CustomerService(
                    new CustomerRepository(),
                    userRepository,
                    logger);

                customerService.AddCustomer(
                    "customer@example.com",
                    "07123456789",
                    20260101,
                    0,
                    0,
                    "testuser");

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == Microsoft.Extensions.Logging.LogLevel.Information &&
                    entry.Message.Contains("Customer added successfully"));
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void AddCustomer_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Database.Configure($"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<CustomerService> logger = new TestLogger<CustomerService>();

                CustomerService customerService = new CustomerService(
                    new CustomerRepository(),
                    new UserRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    customerService.AddCustomer(
                        "customer@example.com",
                        "07123456789",
                        20260101,
                        0,
                        0,
                        "testuser"));

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == Microsoft.Extensions.Logging.LogLevel.Error &&
                    entry.Message.Contains("Failed to add customer") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }

        [Fact]
        public void GetCustomers_ShouldLogErrorAndRethrowWhenDatabaseFails()
        {
            TestDatabase.Initialize();

            try
            {
                string invalidDatabasePath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid().ToString(),
                    "database.db");

                Database.Configure($"Data Source={invalidDatabasePath};Version=3;");

                TestLogger<CustomerService> logger = new TestLogger<CustomerService>();

                CustomerService customerService = new CustomerService(
                    new CustomerRepository(),
                    new UserRepository(),
                    logger);

                Exception exception = Assert.ThrowsAny<Exception>(() =>
                    customerService.GetCustomers());

                Assert.Contains(logger.Entries, entry =>
                    entry.Level == Microsoft.Extensions.Logging.LogLevel.Error &&
                    entry.Message.Contains("Failed to retrieve customers") &&
                    entry.Exception == exception);
            }
            finally
            {
                TestDatabase.Cleanup();
            }
        }
    }
}
