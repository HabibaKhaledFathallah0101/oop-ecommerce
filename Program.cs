using System;
using System.IO;
using E_commerce_project.Models;
using E_commerce_project.Interfaces;

namespace E_commerce_project
{   
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer()
            {
                CustomerName = "Habiba",
                Balance = 1000
            };

            Product expiredCheese = new Product(0.5M)
            {
                Name = "Expired Cheese",
                Price = 100,
                QuantityInStock = 5,
                ExpiryDate = DateTime.Now.AddDays(-1)
            };

            // Out of stock 
            Product limitedBiscuits = new Product(0.7M)
            {
                Name = "Limited Biscuits",
                Price = 150,
                QuantityInStock = 1
            };
            Product cheese = new Product(0.4M)
            {
                Name = "Cheese",
                Price = 100,
                QuantityInStock = 10
            };

            Product biscuits = new Product(0.7M)
            {
                Name = "Biscuits",
                Price = 150,
                QuantityInStock = 10
            };

            Product scratchCard = new Product()
            {
                Name = "Scratch Card",
                Price = 50,
                QuantityInStock = 10
            };
            Product TV = new DigitalProduct()//  true polymorphism
            {
                Name = "Sony TV",
                Price = 500,
                QuantityInStock = 10
            };
            #region Customers
            Cart cart1 = new Cart(customer1);
            #endregion
            #region Cart Items 
            cart1.Add(expiredCheese, 1);      // Expired
            cart1.Add(limitedBiscuits, 2);    // Out of stock
            cart1.Add(cheese, 2);             // ok
            cart1.Add(biscuits, 1);           // ok
            cart1.Add(scratchCard, 2);        // no weight            
            cart1.Add(TV, 1);
            #endregion

            cart1.ShipmentNotice();
            cart1.Checkout();
            TV.Display(TV);
            Console.WriteLine();
            Console.WriteLine($"Customer Balance After Payment: {customer1.Balance}");
        }
    }
}
