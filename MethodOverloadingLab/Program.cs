using MethodOverloadingLab.Demos;
using MethodOverloadingLab.Exercises;

var menuItems = new (string Title, Action Run)[]
{
    ("Basic Method Overloading Demo", BasicMethodOverloadingDemo.Run),
    ("Overload by Parameter Count Demo", OverloadByParameterCountDemo.Run),
    ("Overload by Parameter Type Demo", OverloadByParameterTypeDemo.Run),
    ("Overload by Parameter Order Demo", OverloadByParameterOrderDemo.Run),
    ("Constructor Overloading Demo", ConstructorOverloadingDemo.Run),
    ("Static Method Overloading Demo", StaticMethodOverloadingDemo.Run),
    ("Overloads vs Optional Parameters Demo", OverloadsVsOptionalParametersDemo.Run),
    ("When Overloads Are Better Demo", WhenOverloadsAreBetterDemo.Run),
    ("Bad Optional Parameter API Demo", BadOptionalParameterApiDemo.Run),
    ("Overload Resolution Demo", OverloadResolutionDemo.Run),
    ("Params Overloading Demo", ParamsOverloadingDemo.Run),
    ("Generic Method Overloading Demo", GenericMethodOverloadingDemo.Run),
    ("Inheritance Overloading Demo", InheritanceOverloadingDemo.Run),
    ("Overloading vs Polymorphism Demo", OverloadingVsPolymorphismDemo.Run),
    ("Nullable Overloading Demo", NullableOverloadingDemo.Run),
    ("File Export Service Demo", FileExportServiceDemo.Run),
    ("Overload Explosion Refactoring Demo", OverloadExplosionRefactoringDemo.Run),
    ("Bad Overloading Design Demo", BadOverloadingDesignDemo.Run),
    ("Student Challenges", MethodOverloadingStudentChallenges.Run),
    ("Student Challenge Solutions", MethodOverloadingStudentChallenges.ShowSolutions)
};

while (true)
{
    Console.Clear();
    Console.WriteLine("Method Overloading Lab");
    Console.WriteLine("======================");

    for (var index = 0; index < menuItems.Length; index++)
    {
        Console.WriteLine($"{index + 1}. {menuItems[index].Title}");
    }

    Console.WriteLine("0. Exit");
    Console.Write("Choose a demo: ");

    var input = Console.ReadLine();
    if (input == "0")
    {
        return;
    }

    if (int.TryParse(input, out var choice) && choice >= 1 && choice <= menuItems.Length)
    {
        Console.Clear();
        menuItems[choice - 1].Run();
        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("Invalid choice. Press Enter to try again.");
        Console.ReadLine();
    }
}
