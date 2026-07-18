// Abstract class: it gives a common rule for all payment types.
abstract class Payment
{
    // Child classes must write their own Pay method.
    public abstract void Pay(decimal amount);

    public void ShowPaymentInfo()
    {
        Console.WriteLine("Processing payment...");
    }
}
