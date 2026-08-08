# Liskov Substitution Principle (LSP)

The Liskov Substitution Principle says that a child class should be usable anywhere its parent class is expected, without breaking the program.

In simple words:

- if class B inherits from class A, B should behave like A
- the code should not produce surprising results when you replace one type with another

## Why LSP helps

LSP keeps inheritance safe and predictable because:

- derived classes behave the way callers expect
- code is easier to trust and reuse
- fewer bugs appear when replacing one type with another
- inheritance is used only when it truly makes sense

The common problem happens when a child class changes the behavior of the parent in a way that breaks the caller’s assumptions.

## How to ensure LSP

To follow LSP, ask these questions:

1. Can I replace the base type with the child type without changing the code around it?
2. Does the child class honor the same rules as the parent class?
3. Does inheritance here feel natural, or am I forcing a relationship just to reuse code?

Good signs that LSP is being followed:

- child classes behave consistently with the base class
- methods keep the same meaning across the inheritance chain
- code does not need special checks for a specific child type
- if behavior is different, a separate abstraction is often a better fit

## In this example

The folder contains two code samples:

- `WithoutLsp.cs` shows the problem with using a `Square` where a `Rectangle` is expected
- `WithLsp.cs` uses the `IShape` abstraction so each shape can be used safely through the same contract

### Without LSP

In the bad version, `Square` inherits from `Rectangle`, but it forces both sides to stay equal.
That breaks the expectation of the code that works with a normal rectangle.

### With LSP

In the better version, both shapes implement `IShape`.
The calculator only cares that it can call `Area()`, so each shape can follow its own rules without breaking the caller.

## Simple rule

If a child class cannot safely stand in for its parent, inheritance is probably the wrong design.
