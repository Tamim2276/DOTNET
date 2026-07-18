# Inheritance

Inheritance means one class can take properties and methods from another class.

In this example, the `Dog` class inherits from the `Animal` class. That means `Dog` can use the `Name` property and `Eat()` method from `Animal`.

The `Dog` class also has its own method called `Bark()`. So it gets common behavior from `Animal` and adds behavior that only a dog needs.

## Simple Idea

- A parent class stores common code.
- A child class reuses that code.
- The child class can also add its own code.

So inheritance is like saying: "This class is a more specific version of another class."

## Important: Parent Type Reference

In `BadExample.cs`, this line creates a `Sparrow` object but stores it in a `Bird` variable:

```csharp
Bird sparrow = new Sparrow();
```

Because the variable type is `Bird`, C# only allows methods that exist in the `Bird` class.

So if `TypeOfBird()` exists only inside `Sparrow`, this will not work:

```csharp
sparrow.TypeOfBird();
```

To fix this, put `TypeOfBird()` in the parent class and use `virtual` and `override`:

```csharp
class Bird
{
    public virtual void TypeOfBird()
    {
        Console.WriteLine("This is a bird.");
    }
}

class Sparrow : Bird
{
    public override void TypeOfBird()
    {
        Console.WriteLine("This is a sparrow.");
    }
}
```

Now C# knows every `Bird` has `TypeOfBird()`, and each child class can give its own version.

## Drawback: Liskov Substitution Principle Violation

The Liskov Substitution Principle says a child class should be usable anywhere the parent class is expected.

In `BadExample.cs`, `Sparrow` and `Penguin` both inherit from `Bird`. The problem is that both birds inherit `Fly()`, but a penguin cannot really fly.

So when the code expects every `Bird` to fly, `Penguin` breaks that expectation.

This shows a drawback of inheritance: if the parent class is designed too broadly, some child classes may not really fit.
