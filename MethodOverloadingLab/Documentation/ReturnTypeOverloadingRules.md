# Return Type Overloading Rules

C# does not allow method overloading based only on return type. The method name and parameter list must be different.

This does not compile:

```csharp
static int GetValue()
static string GetValue()
```

The compiler cannot choose between those methods when the caller writes:

```csharp
var result = GetValue();
```

Both methods have the same name and no parameters. The assignment target is not enough to make a safe overload decision.

## Correct alternatives

Use different method names when the operations are different:

```csharp
static int GetNumberValue() => 42;
static string GetTextValue() => "forty-two";
```

Use different parameters when the same operation has different input:

```csharp
static string GetValue(string format) => format == "text" ? "forty-two" : "42";
```

Use a generic method only when the API can honestly support different requested types:

```csharp
static T GetValue<T>()
{
    // Real code should validate supported types and convert carefully.
    throw new NotSupportedException();
}
```

The professional rule is simple: overloads should make calls clearer, not force readers to guess.
