namespace DIP;

public class WithDip
{
    private readonly IMessageSender _messageSender;

    public WithDip(IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Run()
    {
        Console.WriteLine("With DIP:");
        _messageSender.Send("tamim@example.com", "Welcome to the app!");
    }
}

public interface IMessageSender
{
    void Send(string to, string message);
}

public class EmailMessageSender : IMessageSender
{
    public void Send(string to, string message)
    {
        Console.WriteLine($"Email to {to}: {message}");
    }
}

public class SmsMessageSender : IMessageSender
{
    public void Send(string to, string message)
    {
        Console.WriteLine($"SMS to {to}: {message}");
    }
}
