namespace LSP;

public class WithLsp
{
    public void Run()
    {
        Console.WriteLine("With LSP:");

        var shapes = new List<IShape>
        {
            new RectangleShape(5, 10),
            new SquareShape(5)
        };

        var calculator = new ShapeAreaCalculator();

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Shape area: {calculator.Calculate(shape)}");
        }
    }
}

public interface IShape
{
    int Area();
}

public class RectangleShape : IShape
{
    public RectangleShape(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    public int Area()
    {
        return Width * Height;
    }
}

public class SquareShape : IShape
{
    public SquareShape(int side)
    {
        Side = side;
    }

    public int Side { get; }

    public int Area()
    {
        return Side * Side;
    }
}

public class ShapeAreaCalculator
{
    public int Calculate(IShape shape)
    {
        return shape.Area();
    }
}
