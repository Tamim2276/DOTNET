# Polymorphism

Polymorphism means one thing can behave in different ways.

There are two common types of polymorphism:

- Static polymorphism
- Dynamic polymorphism

## Static Polymorphism

Static polymorphism is also called compile-time polymorphism.

It happens when C# decides which method to call while the program is being compiled.

Method overloading is one type of polymorphism. It means using the same method name with different parameter lists.

### Method Overloading

In `Calculator.cs`, the `Calculator` class has three `Add()` methods:

- `Add(int, int)`
- `Add(int, int, int)`
- `Add(double, double)`

All methods have the same name, but they accept different inputs.

When you write:

```csharp
calculator.Add(10, 20);
```

C# knows at compile time that it should call `Add(int, int)`.

### Operator Overloading

Operator overloading is also static polymorphism.

It means giving an operator, like `+`, a special meaning for your own class.

In `Money.cs`, the `Money` class overloads the `+` operator:

```csharp
public static Money operator +(Money firstMoney, Money secondMoney)
```

Now two `Money` objects can be added like this:

```csharp
Money totalAmount = firstAmount + secondAmount;
```

C# knows at compile time that `+` should call the custom operator method from the `Money` class.

## Dynamic Polymorphism

Dynamic polymorphism is also called runtime polymorphism.

It happens when C# decides which method to call while the program is running.

Method overriding is an example of dynamic polymorphism. A parent class can have a `virtual` method, and a child class can replace it using `override`.

In this example, `Animal` has a `virtual` method:

```csharp
public virtual void MakeSound()
```

The `Dog` and `Cat` classes replace it using `override`.

Example:

```csharp
Animal animal = new Dog();
animal.MakeSound();
```

Even though the variable type is `Animal`, C# runs the `Dog` version of `MakeSound()` at runtime.

## Simple Idea

- Static polymorphism happens at compile time.
- Method overloading and operator overloading are static polymorphism.
- Dynamic polymorphism happens at runtime.
- Method overriding is dynamic polymorphism.

So polymorphism is like saying: "Use the same action name, but let different objects respond in their own way."
