# Composition

Composition means building a class by using objects of other classes. It is a **has-a** relationship.

For example, a car **has an** engine and four wheels. A car is not an engine, so it should not inherit from `Engine`.

## Bad: Using Inheritance

The following code says that a `BadCar` **is an** `Engine`:

```csharp
class BadCar : Engine
{
}
```

This causes a logical problem. Since `BadCar` inherits from `Engine`, C# lets us pass a car into a method that needs only an engine:

```csharp
BadCar badCar = new BadCar();
StartAnEngine(badCar); // Allowed, but a car is not an engine.
```

Inheritance is useful only when the child really **is a type of** the parent.

Examples where inheritance makes sense:

```text
Dog is an Animal
SavingsAccount is a BankAccount
```

But this is not true:

```text
Car is an Engine  ✗
Car has an Engine ✓
```

## Good: Using Composition

With composition, `Car` stores an `Engine` object as one of its parts:

```csharp
class Car
{
    private readonly Engine engine;

    public Car(Engine engine)
    {
        this.engine = engine;
    }

    public void StartCar()
    {
        engine.Start();
    }
}
```

Now a `Car` can use the engine, but it cannot pretend to be an engine. The relationship is correct and the code is easier to change—for example, we can provide a different engine object later.

## Rule to Remember

- Use inheritance for an **is-a** relationship.
- Use composition for a **has-a** relationship.
- Prefer composition when one class uses another class as a part.

## Run the Example

From the `Composition` folder, run:

```bash
dotnet run
```

The output first shows that `BadCar` can incorrectly be used as an `Engine`. Then it shows the correct design: a `Car` starts its own `Engine` and uses its four `Wheel` objects.
