namespace DIP;

public class WithoutDip
{
    public void Run()
    {
        Console.WriteLine("Without DIP:");

        var notifier = new NotificationService();
        notifier.SendWelcomeMessage("tamim@example.com");
    }
}

public class NotificationService
{
    private readonly EmailSender _emailSender = new();

    public void SendWelcomeMessage(string email)
    {
        // This class depends directly on a concrete EmailSender.
        // If we want SMS later, we must change this class.
        _emailSender.Send(email, "Welcome to the app!");
    }
}

public class EmailSender
{
    public void Send(string to, string message)
    {
        Console.WriteLine($"Email to {to}: {message}");
    }
}
