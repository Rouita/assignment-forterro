using ProductInventory.Interface;
using ProductInventory.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventory.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public void Add(Product product)
        {
            _products.Add(product);
        }

        public IEnumerable<Product> GetAll()
        {
            return _products.AsReadOnly();
        }

        public IEnumerable<Product> SearchByName(string name)
        {
            return _products
                .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
