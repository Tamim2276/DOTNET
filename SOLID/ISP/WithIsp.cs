namespace ISP;

public class WithIsp
{
    public void Run()
    {
        Console.WriteLine("With ISP:");

        IPrinter printer = new SimplePrinter();
        printer.Print("Monthly report");

        IScanner scanner = new BasicScanner();
        scanner.Scan();

        IFax fax = new NewPrinter();
        fax.Fax();
    }
}

public interface IPrinter
{
    void Print(string document);
}

public interface IScanner
{
    void Scan();
}

public interface IFax
{
    void Fax();
}

public class SimplePrinter : IPrinter
{
    public void Print(string document)
    {
        Console.WriteLine($"Printing: {document}");
    }
}

public class BasicScanner : IScanner
{
    public void Scan()
    {
        Console.WriteLine("Scanning document");
    }
}

public class NewPrinter : IPrinter, IScanner, IFax
{
    public void Print(string document)
    {
        Console.WriteLine($"Printing: {document}");
    }

    public void Scan()
    {
        Console.WriteLine("Scanning document");
    }

    public void Fax()
    {
        Console.WriteLine("Faxing document");
    }
}