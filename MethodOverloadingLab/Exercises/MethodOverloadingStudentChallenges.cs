namespace MethodOverloadingLab.Exercises;

public static class MethodOverloadingStudentChallenges
{
    public static void Run()
    {
        var challenges = new[]
        {
            "1. Implement three overloads of CalculateShippingCost.",
            "2. Implement three overloads of FormatDate.",
            "3. Add constructor overloads for a Product class.",
            "4. Add a generic Print overload and a string-specific Print overload.",
            "5. Add a params-based Sum overload.",
            "6. Create a bad overload design and refactor it.",
            "7. Create an ambiguous overload example and fix it.",
            "8. Refactor an overload-heavy API into an options record.",
            "9. Compare overloads and optional parameters.",
            "10. Design a small service API that uses overloads responsibly."
        };

        foreach (var challenge in challenges)
        {
            Console.WriteLine(challenge);
        }
    }

    public static void ShowSolutions()
    {
        Console.WriteLine(CalculateShippingCost(10m));
        Console.WriteLine(CalculateShippingCost(10m, true));
        Console.WriteLine(CalculateShippingCost(10m, true, "EU"));

        Console.WriteLine(FormatDate(new DateTime(2026, 6, 17)));
        Console.WriteLine(FormatDate(new DateTime(2026, 6, 17), "yyyy-MM-dd"));
        Console.WriteLine(FormatDate(new DateTime(2026, 6, 17), "yyyy-MM-dd", "UTC"));

        Console.WriteLine(new Product("P-100"));
        Console.WriteLine(new Product("P-101", "Keyboard"));
        Console.WriteLine(new Product("P-102", "Mouse", 29.99m));

        Print("specific string overload");
        Print(123);
        Console.WriteLine(Sum(1, 2, 3, 4));

        Console.WriteLine(BadProcess("Anna"));
        Console.WriteLine(ProcessCustomerName("Anna"));

        // Process(null) would be ambiguous if both string and int[] overloads existed.
        Console.WriteLine(Process((string?)null));

        Console.WriteLine(CreateInvoice("INV-1", new InvoiceOptions(IncludeTax: true, IncludePdf: true)));
        Console.WriteLine(SendReceipt("student@example.com", "paid"));
    }

    // Three overloads preserve one conceptual operation: calculate shipping.
    public static decimal CalculateShippingCost(decimal weightKg) => weightKg * 2m;

    public static decimal CalculateShippingCost(decimal weightKg, bool express) =>
        CalculateShippingCost(weightKg) + (express ? 10m : 0m);

    public static decimal CalculateShippingCost(decimal weightKg, bool express, string region) =>
        CalculateShippingCost(weightKg, express) + (region == "EU" ? 5m : 12m);

    public static string FormatDate(DateTime date) => $"{date:d}";

    public static string FormatDate(DateTime date, string format) => date.ToString(format);

    public static string FormatDate(DateTime date, string format, string timeZone) => $"{date.ToString(format)} ({timeZone})";

    public static string Print<T>(T value)
    {
        var message = $"Generic print: {value}";
        Console.WriteLine(message);
        return message;
    }

    public static string Print(string value)
    {
        var message = $"String print: {value}";
        Console.WriteLine(message);
        return message;
    }

    public static int Sum(params int[] numbers) => numbers.Sum();

    public static string BadProcess(string value) => $"Bad API does unrelated work with {value}";

    public static string ProcessCustomerName(string value) => $"Better API validates customer name {value}";

    public static string Process(string? value) => $"Explicit string overload selected: {value ?? "null"}";

    public static string CreateInvoice(string invoiceNumber, InvoiceOptions options) =>
        $"Invoice {invoiceNumber}; tax={options.IncludeTax}; pdf={options.IncludePdf}; format={options.Format}";

    public static string SendReceipt(string to, string status, bool highPriority = false) =>
        $"Receipt to {to}; status={status}; highPriority={highPriority}";
}

public sealed class Product
{
    public Product(string sku)
        : this(sku, "Unnamed product", 0m)
    {
    }

    public Product(string sku, string name)
        : this(sku, name, 0m)
    {
    }

    public Product(string sku, string name, decimal price)
    {
        Sku = sku;
        Name = name;
        Price = price;
    }

    public string Sku { get; }

    public string Name { get; }

    public decimal Price { get; }

    public override string ToString() => $"{Sku}: {Name} ({Price:C})";
}

public record InvoiceOptions(bool IncludeTax = false, bool IncludePdf = false, string Format = "PDF");
