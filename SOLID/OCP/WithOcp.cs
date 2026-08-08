namespace OCP;

public class WithOcp
{
    public void Run()
    {
        Console.WriteLine("With OCP:");

        // var payments = new List<IPaymentMethod>
        // {
        //     new CardPayment(),
        //     new PayPalPayment(),
        //     new BkashPayment()
        // };

        // foreach (var payment in payments)
        // {
        //     payment.Pay(150);
        // }
        var payments = new IPaymentMethod[]
        {
            new CardPayment(),
            new PayPalPayment(),
            new BkashPayment()
        };
        payments[0].Pay(150);
        payments[1].Pay(150);
        payments[2].Pay(150);
    }
}

public interface IPaymentMethod
{
    void Pay(decimal amount);
}

public class CardPayment : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Card payment processed: {amount}");
    }
}

public class PayPalPayment : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"PayPal payment processed: {amount}");
    }
}

public class BkashPayment : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Bkash payment processed: {amount}");
    }
}