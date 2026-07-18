class GoodAbstractionExample
{
    public static void Run()
    {
        Payment cardPayment = new CreditCardPayment();
        Payment bkashPayment = new BkashPayment();

        GoodOrderService cardOrder = new GoodOrderService(cardPayment);
        GoodOrderService bkashOrder = new GoodOrderService(bkashPayment);

        cardOrder.PlaceOrder(1200);
        bkashOrder.PlaceOrder(750);
    }
}

class GoodOrderService
{
    private readonly Payment payment;

    // Good: this class depends on the abstraction, not one fixed payment type.
    public GoodOrderService(Payment payment)
    {
        this.payment = payment;
    }

    public void PlaceOrder(decimal amount)
    {
        Console.WriteLine("Placing order...");
        payment.Pay(amount);
    }
}
