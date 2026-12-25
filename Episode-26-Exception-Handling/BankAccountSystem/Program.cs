using BankAccountSystem.Exceptions;
using BankAccountSystem.Models;

BankAccount account = new BankAccount(120.50m);
account.ShowBalance();

Console.Write("Amount to withdraw: ");
string input = Console.ReadLine() ?? "";

try
{
    decimal amount = decimal.Parse(input);
    account.Withdraw(amount);
    Console.WriteLine($"Withdrew {amount:F2} USD.");
}
catch (FormatException)
{
    Console.WriteLine("Please enter a number.");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine($"Declined: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
finally
{
    account.ShowBalance();
}
