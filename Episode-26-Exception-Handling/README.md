# Episode 26 — C# Exception Handling Explained for Beginners — try, catch, and finally with a Real Project

**Playlist:** Complete C# Course for Beginners · **Channel:** [ITHubCoding](https://www.youtube.com/@ithubcoding)

[⬅ Episode 25](../Episode-25-Abstract-Class-vs-Interface/) · [All episodes](../README.md) · Next episode: coming soon

What happens when a user types `abc` where your program expects an amount? Without exception handling, the
program crashes. In this video we build a small bank account app, watch it really crash, read the crash message, and
fix it step by step with `try`, `catch`, and `finally`, plus our own exception class, `InsufficientFundsException`.

## What you will learn

- What an exception is, and why a method that only prints "Not enough money." is not enough
- `throw`: how a class reports a problem (`ArgumentException` for an amount of zero or less)
- How to read a real unhandled exception: the type, the message, and the line
- `try` and `catch`: handle one type of problem and keep the program running
- How an exception travels up from a method to the code that called it
- Your own exception class: `InsufficientFundsException : Exception`
- Catch order: specific types first, `Exception` last (**CS0160** otherwise)
- `finally`: code that always runs
- When `TryParse` is the better tool
- Common mistakes: an empty `catch` block, and an exception class without `: Exception`

## What is in this folder

| Folder | What it is |
|---|---|
| `BankAccountSystem/` | The project built in the video: `Program.cs`, `Models/BankAccount.cs` and `Exceptions/InsufficientFundsException.cs` |
| `BankAccountSystem.Tests/` | Automated tests (xUnit): the class design, the exceptions, and the real program's output for 10 inputs |
| `ChallengeSolution/` | One possible solution of the challenge: a store checkout with `OutOfStockException` (try it yourself first!) |

## Step by step

### Step 1 — A class that reports problems: `Models/BankAccount.cs`

`Withdraw` (and `Deposit`) **throw** an exception when the amount is zero or less. `throw` stops the method right
there: the balance is never changed.

```csharp
public void Withdraw(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentException(
            "Amount must be positive.");
    }

    Balance -= amount;
}
```

### Step 2 — A real crash

`Program.cs` reads the amount with `decimal.Parse`. Typing `abc` crashes the program (the path is shortened here):

```text
Unhandled exception. System.FormatException: The input string 'abc' was not in a correct format.
   at System.Number.ThrowFormatException[TChar](ReadOnlySpan`1 value)
   at System.Number.ParseDecimal[TChar](ReadOnlySpan`1 value, NumberStyles styles, NumberFormatInfo info)
   at Program.<Main>$(String[] args) in Program.cs:line 8
```

Read it from the top: **Unhandled exception** (nobody caught it), the **type** (`System.FormatException`), the
**message**, and the **line** in your code (`Program.cs:line 8`, the `decimal.Parse` line). Typing `-5` crashes too,
inside `Withdraw`, which was called from `Program.cs` line 9:

```text
Unhandled exception. System.ArgumentException: Amount must be positive.
   at BankAccountSystem.Models.BankAccount.Withdraw(Decimal amount) in Models/BankAccount.cs:line 32
   at Program.<Main>$(String[] args) in Program.cs:line 9
```

### Step 3 — `try` and `catch`

The code that might fail goes into `try`. A `catch` block handles one type of exception, and then the program
continues normally:

```csharp
try
{
    decimal amount = decimal.Parse(input);
    account.Withdraw(amount);
    Console.WriteLine($"Withdrew {amount:F2} USD.");
    account.ShowBalance();
}
catch (FormatException)
{
    Console.WriteLine("Please enter a number.");
}
```

A second block, `catch (ArgumentException ex)`, prints `ex.Message`: the message we gave the exception in `Withdraw`.

### Step 4 — Your own exception: `Exceptions/InsufficientFundsException.cs`

```csharp
namespace BankAccountSystem.Exceptions;

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message)
        : base(message)
    {
    }
}
```

It inherits from `Exception` and passes the message to the base class. `Withdraw` throws it when the balance is too
low, **before** the subtraction, so the balance never goes below zero:

```csharp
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
```

### Step 5 — Catch order

C# checks the `catch` blocks from top to bottom; the first match wins. With `catch (Exception ex)` first, the
blocks below it could never run, so the build fails three times:

```csharp
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
catch (FormatException)
// ... and the other catch blocks
```

```text
Program.cs(21,8): error CS0160: A previous catch clause already catches all exceptions of this or of a super type ('Exception')
Program.cs(25,8): error CS0160: A previous catch clause already catches all exceptions of this or of a super type ('Exception')
Program.cs(29,8): error CS0160: A previous catch clause already catches all exceptions of this or of a super type ('Exception')
```

Specific exceptions first, `Exception` last, as a safety net. A number too big for a `decimal` (29 nines) throws an
`OverflowException`, which has no `catch` of its own, so the last block answers.

### Step 6 — `finally`: the finished `Program.cs`

```csharp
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
```

`finally` always runs: after a successful withdrawal and after every handled error. That is why the balance is
shown in `finally`.

## TryParse or try/catch?

| | `TryParse` | `try` / `catch` |
|---|---|---|
| Best for | input you expect to be wrong | a method that can't do its job |
| Example | the user types `abc` | `Withdraw`: not enough money |
| When it fails | returns `false`: you use `if` | throws: catch it where you can help |

In this video we kept `decimal.Parse` to practise `catch` blocks; in a real app, `decimal.TryParse` is the better
choice for the input (the challenge solution uses `int.TryParse`).

## Common mistakes (all tested)

| Mistake | Real compiler message or result |
|---|---|
| `catch (Exception ex)` before the specific `catch` blocks | `CS0160: A previous catch clause already catches all exceptions of this or of a super type ('Exception')` |
| `public class InsufficientFundsException` (no `: Exception`) | `CS0029` on the `throw`, `CS0155: The type caught or thrown must be derived from System.Exception` on the `catch`, and `CS1061` on `ex.Message` |
| an empty `catch (Exception) { }` | it compiles, but a failed withdrawal says nothing at all |

## Run it

```bash
cd BankAccountSystem
dotnet run
```

Real runs (the typed answer is on the prompt line):

```text
Balance: 120.50 USD
Amount to withdraw: 20
Withdrew 20.00 USD.
Balance: 100.50 USD
```

```text
Balance: 120.50 USD
Amount to withdraw: abc
Please enter a number.
Balance: 120.50 USD
```

```text
Balance: 120.50 USD
Amount to withdraw: -5
Error: Amount must be positive.
Balance: 120.50 USD
```

```text
Balance: 120.50 USD
Amount to withdraw: 500
Declined: Not enough money for 500.00 USD.
Balance: 120.50 USD
```

## Run the tests

```bash
cd BankAccountSystem.Tests
dotnet test
```

Tested with .NET SDK 10.0.116: `Failed:     0, Passed:    26, Skipped:     0, Total:    26`.

## Your challenge

Build a small store checkout: create `OutOfStockException`, which inherits from `Exception`. Give a `Product` class
(`Name`, `Price`, `Stock`) a `Buy(quantity)` method that throws an `ArgumentException` when the quantity is zero or
less, and your `OutOfStockException` when there isn't enough stock. Read the quantity with `int.TryParse`. Catch both
exceptions in the right order, with `Exception` last, and use `finally` to print the stock that is left.

### Solution: `ChallengeSolution/`

```csharp
namespace StoreCheckout.Exceptions;

public class OutOfStockException : Exception
{
    public OutOfStockException(string message)
        : base(message)
    {
    }
}
```

```csharp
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
```

```csharp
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
```

Real runs:

```text
Product: Headphones
Quantity: 2
Total: 91.98 USD
In stock: 1
```

```text
Product: Headphones
Quantity: 5
Sorry: Only 3 left of Headphones.
In stock: 3
```

```text
Product: Headphones
Quantity: 0
Error: Quantity must be positive.
In stock: 3
```

```text
Product: Headphones
Quantity: two
Please enter a whole number.
```

`int.TryParse` handles the input that is expected to be wrong (no exception needed; `two` returns before the `try`).
`Buy` throws when it can't do its job, and `finally` prints the stock after every attempt.

## Video description

The full YouTube description of this video (chapters, official links, notes) is in [video-description.txt](video-description.txt).

---

[⬅ Episode 25](../Episode-25-Abstract-Class-vs-Interface/) · [All episodes](../README.md) · Next episode: coming soon
