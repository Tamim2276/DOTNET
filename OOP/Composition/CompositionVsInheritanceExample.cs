class CompositionVsInheritanceExample
{
    public static void Run()
    {
        Console.WriteLine("Bad inheritance design:");

        BadCar badCar = new BadCar();
        StartAnEngine(badCar);

        Console.WriteLine("Problem: BadCar can be used where an Engine is expected.");
        Console.WriteLine("But a car is not an engine. A car has an engine.");

        Console.WriteLine();
        Console.WriteLine("Good composition design:");

        Engine engine = new Engine();
        Car car = new Car(engine);
        car.StartCar();
    }

    private static void StartAnEngine(Engine engine)
    {
        Console.WriteLine("Starting an engine...");
        engine.Start();
    }
}

// Bad: this says a car IS an engine.
// Because of inheritance, BadCar can be passed anywhere an Engine is needed.
class BadCar : Engine
{
}
