using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMongoDB.Models
{
    public enum ProductName
    {
        Egg,
        Milk,
        Honey
    }

    public class Product
    {   
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonRepresentation(BsonType.String)]
        public ProductName ProductName { get; set; }
        public double Price { get; set;}
        
        public override string ToString()
        {
            return $"{ProductName,-6}    Price: {Price}";
        }
    }
}
