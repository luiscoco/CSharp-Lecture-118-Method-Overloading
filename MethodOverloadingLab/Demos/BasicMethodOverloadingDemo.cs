namespace MethodOverloadingLab.Demos;

public static class BasicMethodOverloadingDemo
{
    public static void Run()
    {
        Console.WriteLine(PrintMessage("Welcome to the lab"));
        Console.WriteLine(PrintMessage("Build clean APIs", "Tip"));
        Console.WriteLine(PrintMessage("same idea, different details", "Important", uppercase: true));
    }

    // Method overloading means using the same method name with different parameter lists.
    // The compiler chooses the correct overload based on the arguments.
    public static string PrintMessage(string message) => message;

    // Overloading is useful when operations have the same conceptual meaning.
    public static string PrintMessage(string message, string prefix) => $"[{prefix}] {message}";

    // Overloading should not be used for unrelated behaviors.
    public static string PrintMessage(string message, string prefix, bool uppercase)
    {
        var formatted = PrintMessage(message, prefix);
        return uppercase ? formatted.ToUpperInvariant() : formatted;
    }
}
