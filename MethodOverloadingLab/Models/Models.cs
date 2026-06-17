namespace MethodOverloadingLab.Models;

public class CustomerProfile
{
    public CustomerProfile(string email)
        : this(email, "Unknown customer", isPremium: false)
    {
    }

    public CustomerProfile(string email, string fullName)
        : this(email, fullName, isPremium: false)
    {
    }

    // Constructor chaining avoids duplicated initialization logic.
    public CustomerProfile(string email, string fullName, bool isPremium)
    {
        Email = email;
        FullName = fullName;
        IsPremium = isPremium;
    }

    public string Email { get; }

    public string FullName { get; }

    public bool IsPremium { get; }

    public override string ToString() => $"{FullName} <{Email}> premium={IsPremium}";
}

public record CreditCardPayment(string CardNumber, decimal Amount);

public record BankTransferPayment(string Iban, decimal Amount);

public record PayPalPayment(string Email, decimal Amount);

public record PaymentResult(string Method, decimal Amount, bool Approved);

public class Animal
{
    public virtual string Name => "animal";
}

public class Dog : Animal
{
    public override string Name => "dog";
}

public class Cat : Animal
{
    public override string Name => "cat";
}

public abstract class NotificationSender
{
    public abstract string Send(string message);
}

public sealed class EmailNotificationSender : NotificationSender
{
    public override string Send(string message) => $"Email sender handled: {message}";
}

public sealed class SmsNotificationSender : NotificationSender
{
    public override string Send(string message) => $"SMS sender handled: {message}";
}
