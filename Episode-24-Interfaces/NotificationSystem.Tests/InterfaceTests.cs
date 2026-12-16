using System.Reflection;

// The tests replace Console.Out, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace NotificationSystem.Tests;

/// <summary>The contract taught in Episode 24: one interface with one method, and no code of its own.</summary>
public class ContractTests
{
    [Fact]
    public void INotificationServiceIsAnInterface()
    {
        Assert.True(typeof(INotificationService).IsInterface);
        Assert.True(typeof(INotificationService).IsPublic);
    }

    [Fact]
    public void TheContractHasExactlyOneMethod_VoidSendNotificationString()
    {
        MemberInfo[] members = typeof(INotificationService).GetMembers();
        MethodInfo method = Assert.Single(typeof(INotificationService).GetMethods());
        Assert.Single(members);
        Assert.Equal("SendNotification", method.Name);
        Assert.Equal(typeof(void), method.ReturnType);
        ParameterInfo parameter = Assert.Single(method.GetParameters());
        Assert.Equal(typeof(string), parameter.ParameterType);
        Assert.Equal("message", parameter.Name);
    }

    [Fact]
    public void TheInterfaceMethodHasNoBody()
    {
        // only WHAT, not HOW: the interface member is abstract (no default implementation)
        Assert.True(typeof(INotificationService).GetMethod("SendNotification")!.IsAbstract);
    }

    [Fact]
    public void AnInterfaceCannotBeInstantiated()
    {
        // mistake 3 of the episode (new INotificationService() is compiler error CS0144); at run time it fails too
        Assert.ThrowsAny<Exception>(() => Activator.CreateInstance(typeof(INotificationService)));
    }
}

/// <summary>Three classes keep the same contract, each in its own way.</summary>
public class ImplementationTests
{
    public static IEnumerable<object[]> Services() => new[]
    {
        new object[] { typeof(EmailNotificationService), "Email" },
        new object[] { typeof(SmsNotificationService), "SMS" },
        new object[] { typeof(PushNotificationService), "Push" },
    };

    [Theory]
    [MemberData(nameof(Services))]
    public void EachServiceIsAnOrdinaryClassThatImplementsTheInterface(Type type, string _)
    {
        Assert.True(type.IsClass && type.IsPublic && !type.IsAbstract);
        Assert.Contains(typeof(INotificationService), type.GetInterfaces());
        Assert.Equal(typeof(object), type.BaseType);  // implementing an interface is not inheriting a class
    }

    [Theory]
    [MemberData(nameof(Services))]
    public void EachServiceHasItsOwnPublicSendNotification(Type type, string _)
    {
        InterfaceMapping map = type.GetInterfaceMap(typeof(INotificationService));
        MethodInfo target = Assert.Single(map.TargetMethods);
        Assert.Equal(type, target.DeclaringType);
        Assert.True(target.IsPublic);  // forgetting public is compiler error CS0737
        Assert.Equal("SendNotification", target.Name);  // a misspelled name is compiler error CS0535
    }

    [Theory]
    [MemberData(nameof(Services))]
    public void EachServiceWritesItsOwnLine(Type type, string channel)
    {
        INotificationService service = (INotificationService)Activator.CreateInstance(type)!;
        string output = Capture.Output(() => service.SendNotification("Your order has been confirmed."));
        Assert.Equal($"{channel} notification sent: Your order has been confirmed.\n", output);
    }

    [Theory]
    [InlineData("Hello")]
    [InlineData("")]
    [InlineData("Your parcel arrives today.")]
    public void TheMessageIsPassedThroughUnchanged(string message)
    {
        INotificationService email = new EmailNotificationService();
        Assert.Equal($"Email notification sent: {message}\n", Capture.Output(() => email.SendNotification(message)));
    }
}

/// <summary>Interface polymorphism: one list, one loop, one call, three behaviors.</summary>
public class PolymorphismTests
{
    [Fact]
    public void OneListOfTheInterfaceTypeRunsEachObjectsOwnVersion()
    {
        List<INotificationService> services = new()
        {
            new EmailNotificationService(),
            new SmsNotificationService(),
            new PushNotificationService(),
        };
        string output = Capture.Output(() =>
        {
            foreach (INotificationService service in services)
            {
                service.SendNotification("Hi");
            }
        });
        Assert.Equal("Email notification sent: Hi\nSMS notification sent: Hi\nPush notification sent: Hi\n", output);
    }

    [Fact]
    public void TheFinishedAppPrintsThreeNotifications()
    {
        MethodInfo main = typeof(INotificationService).Assembly.EntryPoint!;
        object?[] args = main.GetParameters().Length == 0 ? Array.Empty<object?>() : new object?[] { Array.Empty<string>() };
        string output = Capture.Output(() => main.Invoke(null, args));
        Assert.Equal("Email notification sent: Your order has been confirmed.\n" +
                     "SMS notification sent: Your order has been confirmed.\n" +
                     "Push notification sent: Your order has been confirmed.\n", output.Replace("\r\n", "\n"));
    }
}

internal static class Capture
{
    public static string Output(Action action)
    {
        TextWriter original = Console.Out;
        var writer = new StringWriter { NewLine = "\n" };
        Console.SetOut(writer);
        try
        {
            action();
        }
        finally
        {
            Console.SetOut(original);
        }
        return writer.ToString();
    }
}
