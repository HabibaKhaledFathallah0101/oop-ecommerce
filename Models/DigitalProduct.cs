using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce_project.Models
{
    internal class DigitalProduct:Product
    {
        public override decimal GetWeight() => 0;
        public override void Display(Product d)
        {
            Console.WriteLine($"(Digital) Name : {d.Name}, Price : {d.Price}, Quantity In Stock  : {d.QuantityInStock}");
        }
    }
}
