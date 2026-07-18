class CreditCardPayment : Payment
{
    public override void Pay(decimal amount)
    {
        ShowPaymentInfo();
        Console.WriteLine($"Paid {amount} using credit card.");
    }
}
