using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMongoDB.Models
{
    public enum CustomerLevel
    {
        Bronze,
        Silver,
        Gold
    }
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public CustomerLevel Level { get; set; }
        public double Discount { get; set; } 
        public List<Product> Cart { get; set; } = new List<Product>();

        public override string ToString()
        {
            string productInfo = "";

            if(Cart.Count == 0)
            {
                productInfo = "Your shopping cart is empty.";
            }

            foreach(Product p in Cart)
            {
                productInfo += $"/{p.ProductName}";
            }

            return $"Name: {Name}, Password: {Password}, Level: {Level}, Discount: {Discount}, Cart: {productInfo}";
        }

        public bool VerifyPassword(string password)
        {
            return password == Password;
        } 

        public string GetPassword()
        {
            return Password;
        }

        public static Customer CreateRandomCustomer(string name, string password)
{
    Random rdn = new Random();
    int number = rdn.Next(0, 3);

    CustomerLevel level = (CustomerLevel)number;
    double discount = 0;

    switch (level)
    {
        case CustomerLevel.Bronze:
            discount = 0.05;
            break;

        case CustomerLevel.Silver:
            discount = 0.10;
            break;

        case CustomerLevel.Gold:
            discount = 0.15;
            break;

        default:
            discount = 0;
            break;
    }

    return new Customer
    {
        Name = name,
        Password = password,
        Level = level,
        Discount = discount
    };
}
    }
}
