# SOLID Principles

SOLID is a set of five object-oriented design principles that help you write code that is easier to understand, test, change, and maintain.

In simple words, SOLID helps you avoid big messy classes, tight coupling, and code that breaks every time you add a new feature.

## Why we need SOLID

We need SOLID because real projects change over time.
When code follows these principles, it becomes:

- easier to read
- easier to test
- easier to extend
- easier to fix without breaking other parts
- easier to reuse

Without SOLID, code often becomes hard to change because one class does too many things, classes depend on each other too much, and small updates cause new bugs.

## The five SOLID principles

### 1. SRP - Single Responsibility Principle

A class should have only one responsibility, or one reason to change.

Example idea: one class handles report building, another handles saving, another handles notification.

### 2. OCP - Open/Closed Principle

Code should be open for extension, but closed for modification.

Example idea: add a new payment type by creating a new class instead of changing one big `if` or `switch` block.

### 3. LSP - Liskov Substitution Principle

A child class should be usable anywhere its parent class is expected without breaking the program.

Example idea: if a `Square` cannot behave like a normal `Rectangle`, inheritance may not be the right design.

### 4. ISP - Interface Segregation Principle

A class should not be forced to depend on methods it does not use.

Example idea: split one large interface into smaller ones like `IPrinter` and `IScanner`.

### 5. DIP - Dependency Inversion Principle

High-level code should depend on abstractions, not concrete classes.

Example idea: depend on an interface like `IMessageSender` instead of creating an `EmailSender` directly.

## How this folder is organized

Each principle has its own folder with a small code example and a README:

- [SRP](SRP/README.md)
- [OCP](OCP/README.md)
- [LSP](LSP/README.md)
- [ISP](ISP/README.md)
- [DIP](DIP/README.md)

## Simple rule

If your code is easy to change in one place without causing problems in other places, you are probably following SOLID well.
