# Abstraction

Abstraction means showing only the important part of something and hiding the details.

In this folder, there are two examples:

- `BadAbstractionExample.cs`
- `GoodAbstractionExample.cs`

Both examples place an order and take payment, but they are designed differently.

## Simple Idea

- An abstract class can define common rules.
- An abstract method has no body in the parent class.
- Child classes must provide the method body.
- Other code can use the parent type without knowing all the details.

## Bad Abstraction

In `BadAbstractionExample.cs`, `BadOrderService` directly creates a `CreditCardPayment` object:

```csharp
private readonly CreditCardPayment payment = new CreditCardPayment();
```

This is bad because `BadOrderService` is tightly coupled to credit card payment only.

If we want to use `BkashPayment`, we must change the inside code of `BadOrderService`.

## Good Abstraction

In `GoodAbstractionExample.cs`, `GoodOrderService` depends on the abstract class `Payment`:

```csharp
private readonly Payment payment;
```

This is better because `GoodOrderService` does not care whether the payment is done by credit card or bKash.

It only knows that every payment type has a `Pay()` method.

## Why This Is Better

- `GoodOrderService` is loosely coupled.
- New payment types can be added more easily.
- The order code does not need to change for every payment method.
- High-level code depends on abstraction, not concrete classes.

So abstraction is like saying: "Tell me what this object can do, but hide how it does it."
