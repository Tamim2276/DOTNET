class BkashPayment : Payment
{
    public override void Pay(decimal amount)
    {
        ShowPaymentInfo();
        Console.WriteLine($"Paid {amount} using bKash.");
    }
}
