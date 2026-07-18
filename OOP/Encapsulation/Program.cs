// Encapsulation keeps an object's data private
// and controls how other code can change it.

BankAccount account = new BankAccount("Tamim", 1000);

account.Deposit(500);
account.Withdraw(200);

Console.WriteLine($"Account owner: {account.Owner}");
Console.WriteLine($"Current balance: {account.Balance}");

class BankAccount
{
    // Private data cannot be changed directly from outside this class.
    private decimal balance;

    public string Owner { get; }

    // Read-only access lets people see the balance safely.
    public decimal Balance
    {
        get { return balance; }
    }

    // public decimal Balance => balance;
    public BankAccount(string owner, decimal openingBalance)
    {
        Owner = owner;
        balance = openingBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        // The class prevents invalid withdrawals.
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
        }
    }
}
