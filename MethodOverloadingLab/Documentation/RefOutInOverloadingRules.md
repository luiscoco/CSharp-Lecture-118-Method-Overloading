# ref, out, and in Overloading Rules

C# has special rules for `ref`, `out`, and `in` parameters.

You cannot overload methods if the only difference is `ref`, `out`, or `in`:

```csharp
// Does not compile.
static void Update(ref int value) { }
static void Update(out int value) { value = 0; }
```

Those signatures are considered too similar for overload resolution.

You can overload a by-value parameter and a by-reference parameter:

```csharp
static void Update(int value) { }
static void Update(ref int value) { value++; }
```

The caller must use the matching keyword:

```csharp
int number = 10;

Update(number);     // by-value overload
Update(ref number); // by-reference overload
```

`out` is useful when a method needs to assign a value:

```csharp
static bool TryReadScore(out int score)
{
    score = 90;
    return true;
}
```

`in` passes by reference but prevents assignment inside the method:

```csharp
static void Print(in int value)
{
    Console.WriteLine(value);
}
```

Use these overloads carefully. They can be useful for performance or `Try...` patterns, but they can confuse beginners and API users when overused.
