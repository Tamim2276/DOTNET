namespace OCP;

public class WithoutOcp
{
    public void Run()
    {
        Console.WriteLine("Without OCP:");

        var processor = new PaymentProcessor();
        processor.Process("card", 100);
        processor.Process("paypal", 200);
    }
}

public class PaymentProcessor
{
    public void Process(string paymentType, decimal amount)
    {
        // This class violates OCP because every new payment type needs
        // a change inside this same method.
        if (paymentType == "card")
        {
            Console.WriteLine($"Card payment processed: {amount}");
        }
        else if (paymentType == "paypal")
        {
            Console.WriteLine($"PayPal payment processed: {amount}");
        }
        else
        {
            Console.WriteLine("Unsupported payment type");
        }
    }
}