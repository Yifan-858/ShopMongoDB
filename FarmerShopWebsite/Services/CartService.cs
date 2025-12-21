using ShopMongoDB.Models;

namespace FarmerShopWebsite.Services;

public class CartService
{
    public Customer? Customer { get; private set; }

    public void SetCustomer(Customer customer)
    {
        Customer = customer;
    }

    public IReadOnlyList<Product> Items =>
        Customer?.Cart ?? new List<Product>();

    public double GetPrice(Product product)
    {
        if (Customer == null) return product.Price;

        return Math.Round(
            product.Price * (1 - Customer.Discount),
            2);
    }

    public double TotalPrice =>
        Items.Sum(p => GetPrice(p));

    public void Add(Product product)
    {
        Customer?.Cart.Add(product);
    }

    public void Clear()
    {
        Customer?.Cart.Clear();
    }

    public void Remove(Product product)
    {
        Customer?.Cart.Remove(product);
    }

}
