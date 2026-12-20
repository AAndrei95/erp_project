using Digital_Shop_Software.Data.Repositories;
using Microsoft.Extensions.Logging;

namespace Digital_Shop_Software.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository customerRepository;
        private readonly UserRepository userRepository;

        private readonly ILogger<CustomerService> logger;

        public CustomerService() : this(
            new CustomerRepository(),
            new UserRepository(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<CustomerService>.Instance)
        {
        }

        internal CustomerService(
            CustomerRepository customerRepository,
            UserRepository userRepository,
            ILogger<CustomerService> logger)
        {
            this.customerRepository = customerRepository;
            this.userRepository = userRepository;
            this.logger = logger;
        }

        public List<Dictionary<string, object>> GetCustomers()
        {
            try
            {
                return customerRepository.GetCustomers();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve customers");
                throw;
            }
        }

        public void AddCustomer(
            string email,
            string phoneNumber,
            int registered,
            int orderDate,
            int lastOrder,
            string username)
        {
            try
            {
                int userId = userRepository.GetUserId(username);

                customerRepository.AddCustomer(
                    email,
                    phoneNumber,
                    registered,
                    orderDate,
                    lastOrder,
                    userId);

                logger.LogInformation(
                    "Customer added successfully for user {Username}",
                    username);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to add customer for user {Username}",
                    username);

                throw;
            }
        }

       public List<int> GetClientIds()
        {
            try
            {
                return customerRepository.GetClientIds();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve customer IDs");
                throw;
            }
        }

        public void RemoveCustomer(int customerId)
        {
            try
            {
                customerRepository.RemoveCustomer(customerId);

                logger.LogInformation(
                    "Customer {CustomerId} removed successfully",
                    customerId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to remove customer {CustomerId}",
                    customerId);

                throw;
            }
        }

        public void ModifyCustomer(
            int clientId,
            string email,
            string phoneNumber,
            object registered,
            object orderDate,
            object lastOrder,
            string username)
        {
            try
            {
                int userId = userRepository.GetUserId(username);

                customerRepository.ModifyCustomer(
                    clientId,
                    email,
                    phoneNumber,
                    registered,
                    orderDate,
                    lastOrder,
                    userId);

                logger.LogInformation(
                    "Customer {CustomerId} modified successfully",
                    clientId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to modify customer {CustomerId}",
                    clientId);

                throw;
            }
        }
    }
}
