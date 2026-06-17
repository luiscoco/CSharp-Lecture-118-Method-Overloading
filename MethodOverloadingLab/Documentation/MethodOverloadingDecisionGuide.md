# Method Overloading Decision Guide

## Decision table

| Scenario | Recommended approach | Reason | Example |
| --- | --- | --- | --- |
| Same operation, different input count | Method overloading | Keeps one conceptual API | `CalculateTotal(subtotal)` and `CalculateTotal(subtotal, taxRate)` |
| Same operation, simple configuration defaults | Optional parameters | Avoids overload explosion | `SendEmail(to, subject, highPriority: false)` |
| Same operation, many advanced settings | Options object | Easier to evolve | `Export(fileName, new ExportOptions(...))` |
| Parameter order is hard to read | Named arguments or request record | Makes intent visible | `Schedule(new ScheduleRequest(title, date))` |
| Different business operations | Different method names | Prevents misleading APIs | `ProcessOrderId(id)` |
| Type-specific behavior with different input shapes | Method overloading | Keeps calls type-safe | `ProcessPayment(CreditCardPayment payment)` |
| Shared contract with runtime behavior | Polymorphism | Runtime dispatch is the point | `NotificationSender.Send(message)` |
| Type-independent algorithm | Generic method | Avoids duplication | `Print<T>(T value)` |

## 1. When method overloading is a good idea

Use overloads when every overload represents the same conceptual operation and only the input shape changes.

## 2. When method overloading is a bad idea

Avoid overloads when each overload does unrelated work. A shared name should not hide different business meanings.

## 3. When optional parameters are better

Use optional parameters for simple configuration values with safe defaults, especially when the method has one main input shape.

## 4. When different method names are clearer

Use different names when the operation changes: `CreateUserWithEmail`, `CreateUserWithPhone`, and `CreateUserWithExternalId` are clearer than nullable optional parameters.

## 5. When an options object is better

Use an options record when advanced settings grow over time or when many boolean parameters would make call sites hard to read.

## 6. When polymorphism is better

Use polymorphism when objects share a common contract and the runtime type should decide the behavior.

## 7. How to avoid ambiguous overloads

Avoid overload sets that depend heavily on `null`, broad reference types, numeric conversions, or `params` competing with collection overloads. Use explicit casts in demos and clearer names in production APIs.

## 8. How to design overloads for professional APIs

Start with the common case, add only overloads that reduce friction, keep behavior consistent, and move advanced scenarios into request records or options records.
