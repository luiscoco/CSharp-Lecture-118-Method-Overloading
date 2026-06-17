using MethodOverloadingLab.Models;
using MethodOverloadingLab.Services;

namespace MethodOverloadingLab.Demos;

public static class WhenOverloadsAreBetterDemo
{
    public static void Run()
    {
        Console.WriteLine(PaymentProcessor.ProcessPayment(new CreditCardPayment("4111111111111111", 50m)));
        Console.WriteLine(PaymentProcessor.ProcessPayment(new BankTransferPayment("ES9121000418450200051332", 75m)));
        Console.WriteLine(PaymentProcessor.ProcessPayment(new PayPalPayment("buyer@example.com", 25m)));
    }
}

public static class OverloadResolutionDemo
{
    public static void Run()
    {
        Display(10);
        Display(10L);
        Display(10.5);
        Display("hello");
        Display((string?)null);
        Display((object?)null);
    }

    // Exact matches are preferred over conversions.
    public static string Display(int value) => Write($"int overload selected: {value}");

    public static string Display(long value) => Write($"long overload selected: {value}");

    public static string Display(double value) => Write($"double overload selected: {value}");

    public static string Display(object? value) => Write($"object overload selected: {value ?? "null"}");

    public static string Display(string? value) => Write($"string overload selected: {value ?? "null"}");

    private static string Write(string message)
    {
        Console.WriteLine(message);
        return message;
    }
}

public static class ParamsOverloadingDemo
{
    public static void Run()
    {
        Console.WriteLine(Sum(1, 2));
        Console.WriteLine(Sum(1, 2, 3));
        Console.WriteLine(Sum(1, 2, 3, 4, 5));
    }

    // Specific overloads are usually preferred for exact matches.
    public static string Sum(int a, int b) => $"two-int overload selected; result={a + b}";

    public static string Sum(int a, int b, int c) => $"three-int overload selected; result={a + b + c}";

    // params allows callers to pass a variable number of arguments.
    public static string Sum(params int[] numbers) => $"params overload selected; result={numbers.Sum()}";
}

public static class GenericMethodOverloadingDemo
{
    public static void Run()
    {
        Print("hello");
        Print(42);
        Print(new List<int> { 1, 2, 3 });
        Print(new List<string> { "a", "b" });
    }

    // Generic methods can be overloaded.
    public static string Print<T>(T value) => Write($"generic single-value overload selected: {value}");

    public static string Print<T>(IEnumerable<T> values) =>
        Write($"generic sequence overload selected: {string.Join(", ", values)}");

    // A more specific overload can be selected over a generic one.
    public static string Print(string value) => Write($"string-specific overload selected: {value}");

    private static string Write(string message)
    {
        Console.WriteLine(message);
        return message;
    }
}

public static class InheritanceOverloadingDemo
{
    public static void Run()
    {
        Dog dog = new();
        Animal animalDog = new Dog();

        Describe(dog);
        Describe(animalDog);
    }

    // Overload resolution is based on the compile-time type of the argument.
    public static string Describe(Animal animal) => Write($"Animal overload selected for runtime {animal.Name}");

    public static string Describe(Dog dog) => Write($"Dog overload selected for runtime {dog.Name}");

    public static string Describe(Cat cat) => Write($"Cat overload selected for runtime {cat.Name}");

    private static string Write(string message)
    {
        Console.WriteLine(message);
        return message;
    }
}

public static class OverloadingVsPolymorphismDemo
{
    public static void Run()
    {
        Console.WriteLine(Send("student@example.com", "Welcome"));
        Console.WriteLine(Send(34_123_456_789, "Welcome"));

        NotificationSender email = new EmailNotificationSender();
        NotificationSender sms = new SmsNotificationSender();

        Console.WriteLine(email.Send("Runtime polymorphism"));
        Console.WriteLine(sms.Send("Runtime polymorphism"));
    }

    // Overloading is compile-time selection by parameter list.
    public static string Send(string emailAddress, string message) => $"Overload selected for email address {emailAddress}: {message}";

    public static string Send(long phoneNumber, string message) => $"Overload selected for phone number {phoneNumber}: {message}";
}

public static class NullableOverloadingDemo
{
    public static void Run()
    {
        SaveScore(90);
        SaveScore(null);
        SaveScore((int?)90);
    }

    public static string SaveScore(int score) => Write($"int overload selected: {score}");

    // null selects the nullable overload when available.
    public static string SaveScore(int? score) => Write($"nullable int overload selected: {score?.ToString() ?? "no score"}");

    private static string Write(string message)
    {
        Console.WriteLine(message);
        return message;
    }
}

public static class FileExportServiceDemo
{
    public static void Run()
    {
        var service = new FileExportService();

        Console.WriteLine(service.Export("students"));
        Console.WriteLine(service.Export("students", "json"));
        Console.WriteLine(service.Export("students", "zip", compress: true));
        Console.WriteLine(service.Export("students", new ExportOptions("xlsx", Compress: true, Encrypt: true, Overwrite: true)));
    }
}

public static class OverloadExplosionRefactoringDemo
{
    public static void Run()
    {
        Console.WriteLine(ReportGenerator.GenerateReport("Sales"));
        Console.WriteLine(ReportGenerator.GenerateReport("Sales", includeCharts: true, includeSummary: true, includeRawData: true, exportFormat: "XLSX"));
        Console.WriteLine(ReportGenerator.GenerateReport("Sales", new ReportOptions(IncludeRawData: true, ExportFormat: "XLSX")));
    }
}

public static class BadOverloadingDesignDemo
{
    public static void Run()
    {
        Console.WriteLine(Process("Anna"));
        Console.WriteLine(Process(123));
        Console.WriteLine(Process(true));
        Console.WriteLine(Process(new DateTime(2026, 6, 17)));

        Console.WriteLine(ProcessCustomerName("Anna"));
        Console.WriteLine(ProcessOrderId(123));
        Console.WriteLine(ProcessActivationStatus(true));
        Console.WriteLine(ProcessBookingDate(new DateTime(2026, 6, 17)));
    }

    // Bad design: the same name hides unrelated business operations.
    public static string Process(string value) => $"Bad API: validates customer name {value}";

    public static string Process(int value) => $"Bad API: loads order id {value}";

    public static string Process(bool value) => $"Bad API: changes activation status {value}";

    public static string Process(DateTime value) => $"Bad API: books date {value:yyyy-MM-dd}";

    public static string Process(object value) => $"Bad API: logs arbitrary object {value}";

    // Clear names are often better than clever overloads.
    public static string ProcessCustomerName(string value) => $"Validate customer name {value}";

    public static string ProcessOrderId(int value) => $"Load order id {value}";

    public static string ProcessActivationStatus(bool value) => $"Change activation status {value}";

    public static string ProcessBookingDate(DateTime value) => $"Book date {value:yyyy-MM-dd}";
}
