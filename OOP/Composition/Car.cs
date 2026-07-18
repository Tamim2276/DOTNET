class Car
{
    private readonly Engine engine;
    private readonly Wheel[] wheels;

    public Car(Engine engine)
    {
        this.engine = engine;

        // A car is made with four wheels.
        wheels =
        [
            new Wheel(),
            new Wheel(),
            new Wheel(),
            new Wheel()
        ];
    }

    public void StartCar()
    {
        Console.WriteLine("Starting the car...");
        engine.Start();

        foreach (Wheel wheel in wheels)
        {
            wheel.Rotate();
        }
    }
}
