
public class CompositionExample
{
    public static void Run()
    {
        Engine engine = new Engine();
        Car car = new Car(engine);
        car.StartCar();
    }
}