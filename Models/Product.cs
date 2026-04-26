using E_commerce_project.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce_project.Models
{
    internal class Product : IExpire, IShipping
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }

        // Optional Expiry / Shipping
        public DateTime? ExpiryDate { get; set; }
        public decimal? Weight { get; set; } = 0;
        public Product(decimal w)
        {
            Weight = w;
        }
        public Product() { }
        public static Product operator +(Product p1, Product p2)
        {
            decimal w1 = p1.Weight ?? 0; // if null return 0
            decimal w2 = p2.Weight ?? 0;
            return new Product(w1 + w2);
        }
        public bool IsExpire()
        {
            if (ExpiryDate == null) return false;
            return DateTime.Now > ExpiryDate.Value; // el selahya 5lst
        }

        public virtual string GetName() => Name;

        public virtual decimal GetWeight() => Weight ?? 0;
        public virtual void Display(Product p)
        {
            Console.WriteLine($" Name {p.Name} Price {p.Price} Quantity In Stock {p.QuantityInStock}");
        }
    }


}
