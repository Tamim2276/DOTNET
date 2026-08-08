# Open/Closed Principle (OCP)

The Open/Closed Principle says that software entities should be open for extension, but closed for modification.

In simple words:

- open for extension means you can add new behavior
- closed for modification means you should not keep changing the existing working code every time

## Why OCP helps

OCP makes code easier to grow safely because:

- new features can be added with less risk
- existing code stays stable
- changes are easier to test
- the code base becomes easier to maintain

For example, if you need a new payment type or a new discount rule, OCP encourages you to add a new class or strategy instead of editing one big `if` or `switch` block.

## How to ensure OCP

To follow OCP, ask these questions:

1. Can I add a new feature without changing the old classes?
2. Can I use interfaces, inheritance, or polymorphism to plug in new behavior?
3. Is there a large `if` or `switch` statement that will keep growing?

Good signs that OCP is being followed:

- behavior is separated into small classes or methods
- code depends on abstractions instead of concrete details
- new features are added by creating new classes, not rewriting old ones
- logic is easy to swap or extend

## Simple rule

If adding a new feature forces you to edit the same old class every time, OCP is probably being violated.

## In this example

The folder contains two code samples:

- `WithoutOcp.cs` shows a `PaymentProcessor` that uses `if` and `else if` to handle each payment type
- `WithOcp.cs` shows an `IPaymentMethod` interface with separate classes like `CardPayment` and `PayPalPayment`

### Without OCP

In the bad version, the processor must change whenever a new payment type is added.
That means the same class keeps growing and becomes harder to maintain.

### With OCP

In the better version, the main code works with the `IPaymentMethod` abstraction.
To add a new payment type, you create a new class that implements the interface.
The old code stays the same.

### Easy way to remember it

If you keep editing one big `if` or `switch` block, you are probably breaking OCP.
If you can add new behavior by creating a new class, you are following OCP.
