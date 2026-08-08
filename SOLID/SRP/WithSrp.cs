namespace SRP;

public class WithSrp
{
    private readonly ReportBuilder _reportBuilder = new();
    private readonly ReportFormatter _reportFormatter = new();
    private readonly ReportSaver _reportSaver = new();
    private readonly NotificationService _notificationService = new();

    public void Run()
    {
        // Each class has one job only.
        var report = _reportBuilder.Build();
        var formattedReport = _reportFormatter.Format(report);

        _reportSaver.Save(formattedReport);
        _notificationService.Send("Report is ready.");
    }
}

public class ReportBuilder
{
    public string Build()
    {
        return "Sales Report: 100 orders";
    }
}

public class ReportFormatter
{
    public string Format(string report)
    {
        return $"*** {report} ***";
    }
}

public class ReportSaver
{
    public void Save(string content)
    {
        File.WriteAllText("report.txt", content);
        Console.WriteLine("Report saved to report.txt");
    }
}

public class NotificationService
{
    public void Send(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}
