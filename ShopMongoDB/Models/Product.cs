using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMongoDB.Models
{
    public class Product
    {
        public string Name { get; private set;}
        public double Price { get; private set;}

        public override string ToString()
        {
            return $"{Name,-6}    Price: {Price}";
        }
    }
}
