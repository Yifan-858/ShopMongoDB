using MongoDB.Driver;
using ShopMongoDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMongoDB.Data
{
   public class MongoDbService
    {
        private IMongoDatabase db;
        
        public MongoDbService(string connectionString, string database)
        {
            var client = new MongoClient(connectionString);
            db = client.GetDatabase(database);
        }

        public IMongoCollection<Customer> Customers => db.GetCollection<Customer>("Customers");
        public IMongoCollection<Product> Products => db.GetCollection<Product>("Products");

        //Customer CRUD
        public async Task AddCustomer(Customer customer) => await Customers.InsertOneAsync(customer);
        public async Task<List<Customer>> GetAllCustomers() => await Customers.Find(_ => true).ToListAsync();
        public async Task<Customer> GetCustomerByName(string name) => await Customers.Find(c => c.Name == name).FirstOrDefaultAsync();
        public async Task UpdateCustomer(Customer customer) => await Customers.ReplaceOneAsync(c => c.Id == customer.Id, customer);

        //Product CRUD
        public async Task AddProduct(Product product) => await Products.InsertOneAsync(product);
        public async Task<List<Product>> GetAllProducts() => await Products.Find(_ => true).ToListAsync();
        public async Task UpdateProduct(Product product) => await Products.ReplaceOneAsync(p => p.ProductName == product.ProductName, product);
        public async Task DeleteProduct(ProductName productName) => await Products.DeleteOneAsync(p => p.ProductName == productName);
        }
}
