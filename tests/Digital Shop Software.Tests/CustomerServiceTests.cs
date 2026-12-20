
using Digital_Shop_Software.Services;
using Digital_Shop_Software.Data.Repositories;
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
    }
}
