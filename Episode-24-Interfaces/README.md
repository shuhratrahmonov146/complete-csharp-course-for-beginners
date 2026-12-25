# Episode 24 — C# Interfaces Explained for Beginners — Build a Real Notification System

**Playlist:** Complete C# Course for Beginners · **Channel:** [ITHubCoding](https://www.youtube.com/@ithubcoding)

▶ **Watch the video:** https://www.youtube.com/watch?v=HRhOJEZ1Ddc

[⬅ Episode 23](../Episode-23-Abstract-Classes/) · [All episodes](../README.md) · [Episode 25 ➡](../Episode-25-Abstract-Class-vs-Interface/)

Email, SMS and push notifications work very differently, but an application needs **one** simple way to send a
notification. In this video you learn **interfaces**: a contract that says *what* a class must be able to do,
without deciding *how*. We build `NotificationSystem`: one interface, three classes that implement it, and one
`foreach` loop that sends the same message through all of them. The notifications are local simulations (they only
write to the console).

## What you will learn

- What an interface is: a contract (what, not how)
- Declaring an interface: `public interface INotificationService`, and the `I` naming convention
- Interface members: `void SendNotification(string message);` with no method body
- Implementing an interface with a colon, and why the build fails with error **CS0535**
- One interface, three implementations: email, SMS and push
- A `List<INotificationService>` and a `foreach` loop: interface polymorphism
- A class can implement many interfaces, but has only one base class (error **CS1721**)
- Common mistakes: a misspelled method (**CS0535**), the wrong parameter type (**CS0535**), a missing `public`
  (**CS0737**), and `new` on an interface (**CS0144**)
- Interface vs abstract class: a first comparison

## What is in this folder

| Folder | What it is |
|---|---|
| `NotificationSystem/` | The program built in the video: `Interfaces/INotificationService.cs`, `Services/` (three classes) and `Program.cs` |
| `NotificationSystem.Tests/` | Automated tests (xUnit): the contract, the three implementations, and the real program's output |
| `ChallengeSolution/` | One solution of the challenge: `IPaymentMethod`, `CreditCardPayment`, `PayPalPayment` |

## Step by step

### Step 1 — The contract: `Interfaces/INotificationService.cs`

```csharp
// A contract: what every notification service must do
public interface INotificationService
{
    void SendNotification(string message);
}
```

The interface lists **what** every notification service must have. The method ends with a semicolon: there is no
body, so the interface does not decide **how** it works. The capital `I` is a naming convention, not a rule.

### Step 2 — A promise the compiler checks

A class that writes `: INotificationService` after its name promises to keep the contract. An empty class does not:

```csharp
public class EmailNotificationService : INotificationService
{
}
```

```text
Services/EmailNotificationService.cs(1,41): error CS0535: 'EmailNotificationService' does not implement interface member 'INotificationService.SendNotification(string)'
```

### Step 3 — Keep the contract: `Services/EmailNotificationService.cs`

```csharp
public class EmailNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Email notification sent: {message}");
    }
}
```

The method has the same name, parameter type and return type as in the interface, and it is `public`.

### Step 4 — Two more implementations

```csharp
public class SmsNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"SMS notification sent: {message}");
    }
}
```

```csharp
public class PushNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Push notification sent: {message}");
    }
}
```

### Step 5 — One list, one loop: `Program.cs`

```csharp
List<INotificationService> notificationServices = new();
notificationServices.Add(new EmailNotificationService());
notificationServices.Add(new SmsNotificationService());
notificationServices.Add(new PushNotificationService());

string message = "Your order has been confirmed.";

foreach (INotificationService service in notificationServices)
{
    service.SendNotification(message);
}
```

A `List<INotificationService>` can hold any object whose class implements the interface. The loop calls the same
method on each object, and C# runs the version of the actual object:

```text
Email notification sent: Your order has been confirmed.
SMS notification sent: Your order has been confirmed.
Push notification sent: Your order has been confirmed.
```

### Step 6 — Common mistakes (real compiler messages)

A misspelled method name (`SendNotifcation`) is a different method, so the contract is not kept:

```text
Services/SmsNotificationService.cs(1,39): error CS0535: 'SmsNotificationService' does not implement interface member 'INotificationService.SendNotification(string)'
```

An interface is only a contract, so it cannot be created with `new`:

```text
Program.cs(13,33): error CS0144: Cannot create an instance of the abstract type or interface 'INotificationService'
```

A method that is not `public` cannot implement an interface member:

```text
Program.cs(6,39): error CS0737: 'SmsNotificationService' does not implement interface member 'INotificationService.SendNotification(string)'. 'SmsNotificationService.SendNotification(string)' cannot implement an interface member because it is not public.
```

### Step 7 — One base class, many interfaces

A class can implement several interfaces (a comma-separated list after the colon), but it can have only one base
class. If it has both, the base class comes first:

```csharp
public class EmailService
    : ServiceBase, INotificationService, IMessageLogger
```

```text
Program.cs(11,42): error CS1721: Class 'EmailService' cannot have multiple base classes: 'ServiceBase' and 'LoggerBase'
```

## Run it

```bash
cd NotificationSystem
dotnet run
```

```bash
cd NotificationSystem.Tests
dotnet test
```

## Your challenge

Create an interface called `IPaymentMethod` with a method named `ProcessPayment()`. Then create two classes:
`CreditCardPayment` and `PayPalPayment`. Implement the interface in both classes. Finally, create a
`List<IPaymentMethod>` and process each payment using a `foreach` loop. Try it yourself first; one solution is in
`ChallengeSolution/`:

```text
Paid with a credit card.
Paid with PayPal.
```

## Video description

The full YouTube description of this video (chapters, official links, notes) is in [video-description.txt](video-description.txt).

---

[⬅ Episode 23](../Episode-23-Abstract-Classes/) · [All episodes](../README.md) · [Episode 25 ➡](../Episode-25-Abstract-Class-vs-Interface/)
