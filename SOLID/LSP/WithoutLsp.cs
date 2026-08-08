namespace LSP;

public class WithoutLsp
{
    public void Run()
    {
        Console.WriteLine("Without LSP:");

        var calculator = new AreaCalculator();

        Rectangle rectangle = new Rectangle();
        rectangle.Width = 5;
        rectangle.Height = 10;
        Console.WriteLine($"Rectangle area: {calculator.Calculate(rectangle)}");

        // This looks like a Rectangle, but it does not behave like one.
        // The Square changes both sides together, so the client code gets
        // a surprising result.
        Rectangle square = new Square();
        square.Width = 5;
        square.Height = 10;
        Console.WriteLine($"Square used as Rectangle area: {calculator.Calculate(square)}");
    }
}

public class AreaCalculator
{
    public int Calculate(Rectangle rectangle)
    {
        return rectangle.Area();
    }
}

public class Rectangle
{
    public virtual int Width { get; set; }

    public virtual int Height { get; set; }

    public virtual int Area()
    {
        return Width * Height;
    }
}

public class Square : Rectangle
{
    private void SetSide(int value)
    {
        base.Width = value;
        base.Height = value;
    }

    public override int Width
    {
        get { return base.Width; }
        set { SetSide(value); }
    }

    public override int Height
    {
        get { return base.Height; }
        set { SetSide(value); }
    }
}
