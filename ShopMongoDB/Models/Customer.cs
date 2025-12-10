using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMongoDB.Models
{
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public double Discount { get; set; } 
        public string Level { get; set; }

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
                productInfo += $"/{p.Name}";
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
    }
}
