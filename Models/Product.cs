using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventory.Models
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Category { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public Product(string name, string category, decimal price, int quantity)
        {
            Id = Guid.NewGuid();
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
        }
    }
}
