using System.Globalization;

namespace MethodOverloadingLab.Demos;

public static class OverloadByParameterCountDemo
{
    public static void Run()
    {
        Console.WriteLine($"Subtotal only: {CalculateTotal(100m):C}");
        Console.WriteLine($"With tax: {CalculateTotal(100m, 0.21m):C}");
        Console.WriteLine($"With tax and discount: {CalculateTotal(100m, 0.21m, 0.10m):C}");
    }

    // Overloads can differ by the number of parameters.
    public static decimal CalculateTotal(decimal subtotal) => subtotal;

    // Useful when the caller can provide different levels of detail.
    public static decimal CalculateTotal(decimal subtotal, decimal taxRate) => subtotal + subtotal * taxRate;

    // The operation is still the same: calculate a final total.
    public static decimal CalculateTotal(decimal subtotal, decimal taxRate, decimal discountRate)
    {
        var discountedSubtotal = subtotal - subtotal * discountRate;
        return discountedSubtotal + discountedSubtotal * taxRate;
    }
}

public static class OverloadByParameterTypeDemo
{
    public static void Run()
    {
        Console.WriteLine(FormatValue(42));
        Console.WriteLine(FormatValue(19.95m));
        Console.WriteLine(FormatValue(new DateTime(2026, 6, 17)));
        Console.WriteLine(FormatValue(true));
    }

    // Overloads can differ by parameter type. Return type alone cannot overload a method.
    public static string FormatValue(int value) => $"Integer: {value}";

    public static string FormatValue(decimal value) => $"Decimal: {value.ToString("C", CultureInfo.GetCultureInfo("en-US"))}";

    public static string FormatValue(DateTime value) => $"Date: {value:yyyy-MM-dd}";

    public static string FormatValue(bool value) => $"Boolean: {(value ? "Yes" : "No")}";
}

public record ScheduleRequest(string Title, DateTime Date);

public static class OverloadByParameterOrderDemo
{
    public static void Run()
    {
        Schedule("Planning meeting", new DateTime(2026, 6, 17));
        Schedule(new DateTime(2026, 6, 18), "Code review");
        Schedule(new ScheduleRequest("Clearer request object", new DateTime(2026, 6, 19)));
    }

    // Legal because parameter order differs and the types differ, but call sites can be harder to read.
    public static string Schedule(string title, DateTime date) => WriteSchedule(title, date, "title/date overload");

    public static string Schedule(DateTime date, string title) => WriteSchedule(title, date, "date/title overload");

    // A request object is often clearer for business APIs and evolves better over time.
    public static string Schedule(ScheduleRequest request) => WriteSchedule(request.Title, request.Date, "request record");

    private static string WriteSchedule(string title, DateTime date, string overload)
    {
        var message = $"{overload}: {title} on {date:yyyy-MM-dd}";
        Console.WriteLine(message);
        return message;
    }
}
