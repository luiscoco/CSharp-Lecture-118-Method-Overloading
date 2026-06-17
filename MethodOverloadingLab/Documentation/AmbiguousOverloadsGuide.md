# Ambiguous Overloads Guide

Ambiguous overloads happen when the compiler finds more than one matching method and no single overload is clearly better. C# reports this with errors such as `CS0121`.

## Numeric overloads

```csharp
static void Process(int value) { }
static void Process(long value) { }

Process(10);  // int overload
Process(10L); // long overload
```

The literal `10` fits `int` exactly, so the `int` overload is selected. The literal `10L` is a `long`, so the `long` overload is selected.

## Reference type overloads

```csharp
static void Process(string value) { }
static void Process(object value) { }

Process("hello");        // string overload
Process((object)"hello"); // object overload
```

A `string` argument selects the more specific `string` overload. Casting to `object` tells the compiler to use the `object` overload.

## Null can be confusing

```csharp
static void Process(string value) { }
static void Process(int[] values) { }

Process(null); // ambiguous
```

`null` can convert to both `string` and `int[]`. Neither type is more specific than the other, so the compiler cannot choose.

Fix it with an explicit cast:

```csharp
Process((string?)null);
Process((int[]?)null);
```

## params overloads

```csharp
static void Process(IEnumerable<int> values) { }
static void Process(params int[] values) { }

Process(1, 2, 3);       // params overload
Process(new[] { 1, 2 }); // array/sequence-compatible call
```

`params` is convenient, but combining it with broad collection overloads can make call sites harder to predict.

## Design fixes

Use explicit casts for teaching examples, but prefer clearer production APIs:

```csharp
ProcessText(string value)
ProcessNumbers(IEnumerable<int> values)
```

Clear method names are often better than overloads when the operations are not the same conceptual action.
