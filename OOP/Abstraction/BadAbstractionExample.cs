class BadAbstractionExample
{
    public static void Run()
    {
        BadOrderService orderService = new BadOrderService();
        orderService.PlaceOrder(1200);
    }
}

class BadOrderService
{
    // Bad: this class is tightly connected to only CreditCardPayment.
    private readonly CreditCardPayment payment = new CreditCardPayment();

    public void PlaceOrder(decimal amount)
    {
        Console.WriteLine("Placing order...");
        payment.Pay(amount);
    }
}
