using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce_project.Models
{
    internal class Cart
    {
        List<CartItem> items = new List<CartItem>(); // Composition 
        public Customer c { get; set; }

        public Cart(Customer c)
        {
            this.c = c;
        }
        public void Add(Product pro, int Quantity)
        {
            var PricePerProduct = pro.Price * Quantity;
            if (c.Balance < PricePerProduct)
            {
                Console.WriteLine($"Error, Cant Add {pro.Name} with Price {PricePerProduct} To Your Cart because Your Balance only {c.Balance}.");
                return;
            }
            if (pro.QuantityInStock < Quantity)
            {
                Console.WriteLine($"Error, Only {pro.QuantityInStock} is available of {pro.Name}");
                return;
            }
            if (pro.IsExpire())
            {
                Console.WriteLine($"Error, Cant Add {pro.Name} To Your Cart Bec Its Expired.");
                return;
            }
            items.Add(new CartItem()
            {
                produc = pro,
                NeededQuantity = Quantity
            });
            pro.QuantityInStock -= Quantity;
        }
        public decimal TotalWeight()
        {
            Product total = new Product(0);
            foreach (var item in items)
            {
                total += item.produc;
            }
            return total.Weight ?? 0;
        }
        public void ShipmentNotice()
        {
            Console.WriteLine("** Shipment notice **");
            foreach (var item in items)
            {
                if (item.produc.Weight == 0)
                {
                    continue;
                }
                Console.WriteLine($"{item.NeededQuantity}x {item.produc.Name} {item.produc.Weight * 1000} g");
            }
            Console.WriteLine($"Total package weight {TotalWeight()} kg ");
        }
        public void Checkout()
        {
            Console.WriteLine();
            Console.WriteLine("** Checkout receipt **");

            if (items.Count == 0)
            {
                Console.WriteLine("Error: Cart is empty");
                return;
            }
            foreach (var item in items)
            {
                var PricePerProduct = (item.NeededQuantity) * (item.produc.Price);
                if (item.produc.Weight == 0)
                {
                    Console.Write("(Digital)");
                }
                Console.WriteLine($"{item.NeededQuantity}x {item.produc.Name} {PricePerProduct}  ");
            }
            Console.WriteLine("--------------------------");
            Console.WriteLine($"SubTotal {SubTotal()}");
            Console.WriteLine($"Shipping {Shipping()}");
            Console.WriteLine($"Amount {SubTotal() + Shipping()}");
            c.Balance -= SubTotal() + Shipping();
        }
        public decimal SubTotal()
        {
            decimal subtotal = 0;
            foreach (var item in items)
            {
                subtotal += (item.NeededQuantity) * (item.produc.Price);
            }
            return subtotal;
        }
        public decimal Shipping()
        {
            if (TotalWeight() != 0)
            {
                var shipping = (int)TotalWeight() * 30;
                return shipping;
            }
            return 0;
        }

    }

}

