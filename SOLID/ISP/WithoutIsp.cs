namespace ISP;

public class WithoutIsp
{
    public void Run()
    {
        Console.WriteLine("Without ISP:");

        IOfficeMachine printer = new OldPrinter();
        printer.Print("Monthly report");

        try
        {
            printer.Scan();
        }
        catch (NotSupportedException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

public interface IOfficeMachine
{
    void Print(string document);

    void Scan();

    void Fax();
}

public class OldPrinter : IOfficeMachine
{
    public void Print(string document)
    {
        Console.WriteLine($"Printing: {document}");
    }

    public void Scan()
    {
        throw new NotSupportedException("This printer cannot scan.");
    }

    public void Fax()
    {
        throw new NotSupportedException("This printer cannot fax.");
    }
}