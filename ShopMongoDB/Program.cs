using ShopMongoDB.Data;
using ShopMongoDB.Models;

namespace ShopMongoDB
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var mongodb = new MongoDbService("FarmerMarketDB");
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
