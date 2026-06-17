using MethodOverloadingLab.Models;
using MethodOverloadingLab.Services;

namespace MethodOverloadingLab.Demos;

public static class ConstructorOverloadingDemo
{
    public static void Run()
    {
        var emailOnly = new CustomerProfile("anna@example.com");
        var named = new CustomerProfile("ben@example.com", "Ben Ruiz");
        var premium = new CustomerProfile("carla@example.com", "Carla Diaz", isPremium: true);

        Console.WriteLine(emailOnly);
        Console.WriteLine(named);
        Console.WriteLine(premium);
    }
}

public static class StaticMethodOverloadingDemo
{
    public static void Run()
    {
        Console.WriteLine(CurrencyFormatter.Format(120m));
        Console.WriteLine(CurrencyFormatter.Format(120m, "EUR"));
        Console.WriteLine(CurrencyFormatter.Format(120m, "EUR", "es-ES"));
    }
}

public static class OverloadsVsOptionalParametersDemo
{
    public static void Run()
    {
        SendEmail("student@example.com", "Welcome");
        SendEmail("student@example.com", "Action needed", highPriority: true);
        SendEmail("student@example.com", "Invoice", highPriority: false, "billing");
        SendEmailClean("student@example.com", "Clean API", template: "course");
    }

    // Overloads are useful when there are meaningfully different ways to call a method.
    public static string SendEmail(string to, string subject) => SendEmail(to, subject, highPriority: false);

    public static string SendEmail(string to, string subject, bool highPriority) => SendEmail(to, subject, highPriority, "default");

    public static string SendEmail(string to, string subject, bool highPriority, string template)
    {
        var message = $"Email to {to}: {subject}; priority={highPriority}; template={template}";
        Console.WriteLine(message);
        return message;
    }

    // Optional parameters are useful when parameters are simple configuration values.
    public static string SendEmailClean(
        string to,
        string subject,
        bool highPriority = false,
        string template = "default") => SendEmail(to, subject, highPriority, template);
}

public static class BadOptionalParameterApiDemo
{
    public static void Run()
    {
        Console.WriteLine(CreateUser(email: "anna@example.com"));
        Console.WriteLine(CreateUser(phone: "+34123456789"));
        Console.WriteLine(CreateUser(externalId: "EXT-123"));

        Console.WriteLine(CreateUserWithEmail("anna@example.com"));
        Console.WriteLine(CreateUserWithPhone("+34123456789"));
        Console.WriteLine(CreateUserWithExternalId("EXT-123"));
    }

    // Optional nullable parameters can hide invalid combinations.
    public static string CreateUser(string? email = null, string? phone = null, string? externalId = null) =>
        $"Unclear user creation: email={email ?? "-"}, phone={phone ?? "-"}, externalId={externalId ?? "-"}";

    // Sometimes different method names are clearer than overloads.
    public static string CreateUserWithEmail(string email) => $"Create user with email: {email}";

    public static string CreateUserWithPhone(string phone) => $"Create user with phone: {phone}";

    public static string CreateUserWithExternalId(string externalId) => $"Create user with external id: {externalId}";
}
