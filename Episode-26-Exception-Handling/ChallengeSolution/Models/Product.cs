using StoreCheckout.Exceptions;

namespace StoreCheckout.Models;

public class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }

    public decimal Buy(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be positive.");
        }

        if (quantity > Stock)
        {
            throw new OutOfStockException(
                $"Only {Stock} left of {Name}.");
        }

        Stock -= quantity;
        return quantity * Price;
    }
}
