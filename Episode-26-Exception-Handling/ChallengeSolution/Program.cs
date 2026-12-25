using StoreCheckout.Exceptions;
using StoreCheckout.Models;

Product product = new Product("Headphones", 45.99m, 3);
Console.WriteLine($"Product: {product.Name}");

Console.Write("Quantity: ");
string input = Console.ReadLine() ?? "";

if (!int.TryParse(input, out int quantity))
{
    Console.WriteLine("Please enter a whole number.");
    return;
}

try
{
    decimal total = product.Buy(quantity);
    Console.WriteLine($"Total: {total:F2} USD");
}
catch (OutOfStockException ex)
{
    Console.WriteLine($"Sorry: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
finally
{
    Console.WriteLine($"In stock: {product.Stock}");
}
