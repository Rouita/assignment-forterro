using ProductInventory.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventory.Interface
{
    public interface IProductService
    {
        void AddProduct(string name, string category, decimal price, int quantity);
        IEnumerable<Product> GetAllProducts();
        IEnumerable<Product> SearchProducts(string name);
    }
}
