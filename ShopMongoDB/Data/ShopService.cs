using ShopMongoDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMongoDB.Data
{
    public class ShopService
    {
        private MongoDbService mongodb;
        private double currencySelected = 1;
        private string currencySign = "kr";

        public ShopService(MongoDbService mongoService)
        {
            mongodb = mongoService;
        }

        public async Task WelcomeMenuAsync()
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.Clear();
                Console.WriteLine("=== Welcome to Farmer Market ===");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await RegisterAsync();
                        break;
                    case "2":
                        var currentUser = await LoginAsync();
                        if(currentUser != null)
                            await ProductMenuAsync(currentUser);
                        break;
                    case "3":
                        inMenu = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        private async Task RegisterAsync()
        {
            Console.Clear();
            Console.Write("Your Name: ");
            string name = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            Customer newCustomer = Customer.CreateRandomCustomer(name, password);
            await mongodb.AddCustomer(newCustomer);

            Console.WriteLine($"Registered successfully! Welcome {newCustomer.Level} customer {name}!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private async Task<Customer> LoginAsync()
        {
            Console.Clear();
            Console.Write("User Name: ");
            string name = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            var customer = await mongodb.GetCustomerByName(name);
            if(customer == null)
            {
                Console.WriteLine("User not found. Press any key to continue.");
                Console.ReadKey();
                return null;
            }

            if(!customer.VerifyPassword(password))
            {
                Console.WriteLine("Invalid password. Press any key to continue.");
                Console.ReadKey();
                return null;
            }

            Console.WriteLine($"Logged in! Welcome {customer.Level} Customer {customer.Name}!");
            Console.ReadKey();
            return customer;
        }

        private async Task ProductMenuAsync(Customer customer)
        {
            bool inProductMenu = true;
            var inventory = await mongodb.GetAllProducts();

            while (inProductMenu)
            {
                Console.Clear();
                Console.WriteLine($"Welcome {customer.Level} Customer {customer.Name}!");
                for(int i=0; i<inventory.Count; i++)
                {
                    double price = Math.Round(inventory[i].Price*currencySelected*(1-customer.Discount),1);
                    Console.WriteLine($"{i+1}. {inventory[i].ProductName} - {price}{currencySign}");
                }
                Console.WriteLine($"{inventory.Count+1}. View Cart");
                Console.WriteLine($"{inventory.Count+2}. Checkout");
                Console.WriteLine($"{inventory.Count+3}. Logout");

                var choice = Console.ReadLine();
                if(int.TryParse(choice, out int num))
                {
                    if(num >=1 && num <= inventory.Count)
                    {
                        customer.Cart.Add(inventory[num-1]);
                        await mongodb.UpdateCustomer(customer);
                        Console.WriteLine($"{inventory[num-1].ProductName} added to cart. Press key to continue.");
                        Console.ReadKey();
                    }
                    else if(num == inventory.Count+1) ShowCart(customer);
                    else if(num == inventory.Count+2) { CheckOut(customer); await mongodb.UpdateCustomer(customer); }
                    else if(num == inventory.Count+3) inProductMenu = false;
                }
            }
        }

        private void ShowCart(Customer customer)
        {
            Console.Clear();
            if(customer.Cart.Count == 0) Console.WriteLine("Your cart is empty.");
            else
            {
                double total = 0;
                foreach(var p in customer.Cart)
                {
                    double price = Math.Round(p.Price*currencySelected*(1-customer.Discount),1);
                    Console.WriteLine($"{p.ProductName} - {price}{currencySign}");
                    total += price;
                }
                Console.WriteLine($"Total: {total}{currencySign}");
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private void CheckOut(Customer customer)
        {
            if(customer.Cart.Count > 0)
            {
                double total = customer.Cart.Sum(p => p.Price*currencySelected*(1-customer.Discount));
                customer.Cart.Clear();
                Console.WriteLine($"Payment received: {Math.Round(total,1)}{currencySign}. Thank you!");
            }
            else Console.WriteLine("Cart is empty.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
