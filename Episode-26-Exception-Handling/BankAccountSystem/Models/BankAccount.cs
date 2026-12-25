using BankAccountSystem.Exceptions;

namespace BankAccountSystem.Models;

public class BankAccount
{
    public decimal Balance { get; private set; }

    public BankAccount(decimal balance)
    {
        Balance = balance;
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Balance: {Balance:F2} USD");
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be positive.");
        }

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be positive.");
        }

        if (amount > Balance)
        {
            throw new InsufficientFundsException(
                $"Not enough money for {amount:F2} USD.");
        }

        Balance -= amount;
    }
}
