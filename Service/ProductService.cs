using ProductInventory.Infrastructure.Logging;
using ProductInventory.Interface;
using ProductInventory.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventory.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IAppLogger _logger;

        public ProductService(IProductRepository repository, IAppLogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public void AddProduct(string name, string category, decimal price, int quantity)
        {
            _logger.LogInfo($"Attempting to add product: '{name}'");

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }

            if (price < 0)
            {
                throw new ArgumentException("Price cannot be negative.");
            }

            if (quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }

            var product = new Product(name, category, price, quantity);
            _repository.Add(product);

        }

        public IEnumerable<Product> GetAllProducts()
        {
            _logger.LogInfo("Fetching all products.");
            return _repository.GetAll();
        }

        public IEnumerable<Product> SearchProducts(string name)
        {
            _logger.LogInfo($"Searching products with name containing: '{name}'");
            var results = _repository.SearchByName(name);
            _logger.LogInfo($"Search returned {results.Count()} result(s).");
            return results;
        }
    }
}
