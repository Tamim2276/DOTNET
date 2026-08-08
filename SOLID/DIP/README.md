# Dependency Inversion Principle (DIP)

The Dependency Inversion Principle says that high-level code should not depend on low-level code directly.
Both should depend on abstractions.

In simple words:

- depend on interfaces, not concrete classes
- keep important business logic independent from implementation details
- make it easy to swap one implementation for another

## Why DIP helps

DIP makes code easier to change because:

- you can replace one implementation without rewriting the main logic
- code becomes easier to test
- the design is less tightly coupled
- adding new behavior does not force big changes in existing classes

This principle is useful when a class creates or uses another concrete class directly, because that makes the code harder to extend.

## How to ensure DIP

To follow DIP, ask these questions:

1. Is my high-level class depending on a concrete class?
2. Can I hide the implementation behind an interface or abstraction?
3. Can I inject the dependency instead of creating it directly inside the class?

Good signs that DIP is being followed:

- business logic depends on interfaces
- concrete classes are chosen outside the main logic
- dependencies can be swapped easily
- code is easier to test with mock or fake implementations

## In this example

The folder contains two code samples:

- `WithoutDip.cs` shows a `NotificationService` that directly creates an `EmailSender`
- `WithDip.cs` shows `WithDip` depending on `IMessageSender` instead

### Without DIP

In the bad version, the notification service knows about `EmailSender` directly.
If you want SMS later, you must change the service itself.

### With DIP

In the better version, the main class depends on `IMessageSender`.
You can pass in `EmailMessageSender` or `SmsMessageSender` without changing the high-level code.

## Simple rule

If your main class creates or depends on a concrete implementation directly, DIP is probably not being followed.
