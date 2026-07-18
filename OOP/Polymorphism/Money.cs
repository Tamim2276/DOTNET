class Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        Amount = amount;
    }

    // This lets us use the + operator with Money objects.
    public static Money operator +(Money firstMoney, Money secondMoney)
    {
        return new Money(firstMoney.Amount + secondMoney.Amount);
    }

    public override string ToString()
    {
        return $"Total money: {Amount}";
    }
}
