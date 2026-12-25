using System.Globalization;
using BankAccountSystem.Exceptions;
using BankAccountSystem.Models;

// The tests replace Console.In and Console.Out, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace BankAccountSystem.Tests;

static class Console2
{
    /// <summary>Runs code with the given keyboard input and returns what it printed
    /// (money is printed with en-US formatting: 120.50).</summary>
    public static string Run(Action action, string? input = null)
    {
        var oldOut = Console.Out;
        var oldIn = Console.In;
        var oldCulture = CultureInfo.CurrentCulture;
        var writer = new StringWriter { NewLine = "\n" };
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            Console.SetOut(writer);
            Console.SetIn(new StringReader(input ?? ""));
            action();
        }
        finally
        {
            Console.SetOut(oldOut);
            Console.SetIn(oldIn);
            CultureInfo.CurrentCulture = oldCulture;
        }
        return writer.ToString();
    }

    /// <summary>Runs the real app (Program.cs) and types one line.</summary>
    public static string App(string? typed)
    {
        var entry = typeof(BankAccount).Assembly.EntryPoint!;
        return Run(() => entry.Invoke(null, entry.GetParameters().Length == 0
            ? null : new object[] { Array.Empty<string>() }), typed == null ? null : typed + "\n");
    }
}

/// <summary>The design taught in Episode 26.</summary>
public class DesignTests
{
    [Fact]
    public void InsufficientFundsExceptionInheritsFromException()
    {
        Assert.Equal(typeof(Exception), typeof(InsufficientFundsException).BaseType);
        Assert.True(typeof(Exception).IsAssignableFrom(typeof(InsufficientFundsException)));
    }

    [Fact]
    public void TheCustomExceptionPassesItsMessageToTheBaseClass()
    {
        var ex = new InsufficientFundsException("Not enough money.");
        Assert.Equal("Not enough money.", ex.Message);
        Assert.NotNull(typeof(InsufficientFundsException).GetConstructor(new[] { typeof(string) }));
    }

    [Fact]
    public void BalanceCanOnlyBeChangedInsideTheClass()
    {
        var balance = typeof(BankAccount).GetProperty("Balance")!;
        Assert.Equal(typeof(decimal), balance.PropertyType);
        Assert.Null(balance.GetSetMethod());           // no public setter
        Assert.NotNull(balance.GetSetMethod(true));    // a private one
    }

    [Fact]
    public void NamespacesMatchTheFolders()
    {
        Assert.Equal("BankAccountSystem.Models", typeof(BankAccount).Namespace);
        Assert.Equal("BankAccountSystem.Exceptions", typeof(InsufficientFundsException).Namespace);
    }
}

/// <summary>What the BankAccount does, and what it throws.</summary>
public class BankAccountTests
{
    [Fact]
    public void TheConstructorSetsTheStartingBalance()
    {
        Assert.Equal(120.50m, new BankAccount(120.50m).Balance);
    }

    [Fact]
    public void ShowBalancePrintsTheBalanceWithTwoDecimals()
    {
        Assert.Equal("Balance: 120.50 USD\n", Console2.Run(() => new BankAccount(120.50m).ShowBalance()));
    }

    [Fact]
    public void DepositAddsTheAmount()
    {
        var account = new BankAccount(120.50m);
        account.Deposit(30m);
        Assert.Equal(150.50m, account.Balance);
    }

    [Fact]
    public void WithdrawSubtractsTheAmount()
    {
        var account = new BankAccount(120.50m);
        account.Withdraw(20m);
        Assert.Equal(100.50m, account.Balance);
    }

    [Fact]
    public void YouCanWithdrawTheWholeBalance()
    {
        var account = new BankAccount(120.50m);
        account.Withdraw(120.50m);
        Assert.Equal(0m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void DepositThrowsArgumentExceptionForZeroOrLess(int amount)
    {
        var account = new BankAccount(120.50m);
        var ex = Assert.Throws<ArgumentException>(() => account.Deposit(amount));
        Assert.Equal("Amount must be positive.", ex.Message);
        Assert.Equal(120.50m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void WithdrawThrowsArgumentExceptionForZeroOrLess(int amount)
    {
        var account = new BankAccount(120.50m);
        var ex = Assert.Throws<ArgumentException>(() => account.Withdraw(amount));
        Assert.Equal("Amount must be positive.", ex.Message);
        Assert.Equal(120.50m, account.Balance);
    }

    [Theory]
    [InlineData("500", "Not enough money for 500.00 USD.")]
    [InlineData("120.51", "Not enough money for 120.51 USD.")]
    public void WithdrawThrowsInsufficientFundsWhenTheBalanceIsTooLow(string amount, string message)
    {
        var account = new BankAccount(120.50m);
        string? actual = null;
        Console2.Run(() =>
        {
            var ex = Assert.Throws<InsufficientFundsException>(
                () => account.Withdraw(decimal.Parse(amount, CultureInfo.InvariantCulture)));
            actual = ex.Message;
        });
        Assert.Equal(message, actual);
        Assert.Equal(120.50m, account.Balance); // thrown before the subtraction
    }

    [Fact]
    public void TheCustomExceptionCanBeCaughtAsException()
    {
        var account = new BankAccount(10m);
        Exception? caught = null;
        try
        {
            account.Withdraw(20m);
        }
        catch (Exception ex)
        {
            caught = ex;
        }
        Assert.IsType<InsufficientFundsException>(caught);
    }
}

/// <summary>The finished app (Program.cs), run through its real entry point with typed input.</summary>
public class AppTests
{
    [Theory]
    [InlineData("20", "Withdrew 20.00 USD.", "100.50")]
    [InlineData("120.50", "Withdrew 120.50 USD.", "0.00")]
    [InlineData("abc", "Please enter a number.", "120.50")]
    [InlineData("", "Please enter a number.", "120.50")]
    [InlineData("-5", "Error: Amount must be positive.", "120.50")]
    [InlineData("0", "Error: Amount must be positive.", "120.50")]
    [InlineData("500", "Declined: Not enough money for 500.00 USD.", "120.50")]
    [InlineData("120.51", "Declined: Not enough money for 120.51 USD.", "120.50")]
    [InlineData("99999999999999999999999999999",
        "Unexpected error: Value was either too large or too small for a Decimal.", "120.50")]
    [InlineData(null, "Please enter a number.", "120.50")] // no input at all: ReadLine() returns null
    public void EveryInputGetsAnAnswerAndFinallyShowsTheBalance(string? typed, string answer, string balance)
    {
        string output = Console2.App(typed);
        Assert.Equal("Balance: 120.50 USD\nAmount to withdraw: " + answer + "\n" +
                     "Balance: " + balance + " USD\n", output);
    }
}
