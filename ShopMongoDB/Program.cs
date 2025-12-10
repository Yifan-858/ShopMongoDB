using ShopMongoDB.Data;
using ShopMongoDB.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace ShopMongoDB
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            IConfiguration config = builder.Build();

            var mongoSettings = config.GetSection("MongoDbSettings").Get<MongoDbSettings>();

            var mongodb  = new MongoDbService(mongoSettings.ConnectionString, mongoSettings.DatabaseName);

            var shop = new ShopService(mongodb);

            var products = await mongodb.GetAllProducts();

            if(products.Count == 0)
            {
                await mongodb.AddProduct(new Product { ProductName = ProductName.Egg, Price = 0.5 });
                await mongodb.AddProduct(new Product { ProductName = ProductName.Milk, Price = 1.2 });
                await mongodb.AddProduct(new Product { ProductName = ProductName.Honey, Price = 5.0 });
            }

            await shop.WelcomeMenuAsync();
           
        }
    }
}
