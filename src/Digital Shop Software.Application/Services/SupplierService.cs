using Digital_Shop_Software.Data.Repositories;
using Microsoft.Extensions.Logging;

namespace Digital_Shop_Software.Services
{
    public class SupplierService
    {
        private readonly SupplierRepository supplierRepository;
        private readonly ILogger<SupplierService> logger;

        public SupplierService() : this(
            new SupplierRepository(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<SupplierService>.Instance)
        {
        }

        internal SupplierService(
            SupplierRepository supplierRepository,
            ILogger<SupplierService> logger)
        {
            this.supplierRepository = supplierRepository;
            this.logger = logger;
        }

        public List<Dictionary<string, object>> GetSuppliers()
        {
            try
            {
                return supplierRepository.GetSuppliers();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve suppliers");
                throw;
            }
        }

        public List<string> GetSupplierNames()
        {
            try
            {
                return supplierRepository.GetSupplierNames();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to retrieve supplier names");
                throw;
            }
        }

        public void AddSupplier(
            string supplierName,
            string description,
            string email,
            string phoneNumber,
            string representative)
        {
            try
            {
                supplierRepository.AddSupplier(
                    supplierName,
                    description,
                    email,
                    phoneNumber,
                    representative);

                logger.LogInformation(
                    "Supplier {SupplierName} added successfully",
                    supplierName);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to add supplier {SupplierName}",
                    supplierName);
                throw;
            }
        }

        public void RemoveSupplier(int supplierId)
        {
            try
            {
                supplierRepository.RemoveSupplier(supplierId);

                logger.LogInformation(
                    "Supplier {SupplierId} removed successfully",
                    supplierId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to remove supplier {SupplierId}",
                    supplierId);
                throw;
            }
        }

        public void ModifySupplier(
            int supplierId,
            object supplierName,
            object description,
            object email,
            object phoneNumber,
            object representative)
        {
            try
            {
                supplierRepository.ModifySupplier(
                    supplierId,
                    supplierName,
                    description,
                    email,
                    phoneNumber,
                    representative);

                logger.LogInformation(
                    "Supplier {SupplierId} modified successfully",
                    supplierId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to modify supplier {SupplierId}",
                    supplierId);
                throw;
            }
        }
    }
}
