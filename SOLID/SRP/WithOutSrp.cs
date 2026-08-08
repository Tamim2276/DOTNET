namespace SRP;

public class WithOutSrp
{
    public void Run()
    {
        // This class does too many jobs at once:
        // 1. creates the report data
        // 2. formats the report
        // 3. saves it to a file
        // 4. sends a notification
        //
        // If one responsibility changes, this class must change too.
        var report = CreateReport();
        var formattedReport = FormatReport(report);

        SaveToFile(formattedReport);
        SendEmail("Report is ready.");
    }

    private string CreateReport()
    {
        return "Sales Report: 100 orders";
    }

    private string FormatReport(string report)
    {
        return $"*** {report} ***";
    }

    private void SaveToFile(string content)
    {
        File.WriteAllText("report.txt", content);
        Console.WriteLine("Report saved to report.txt");
    }

    private void SendEmail(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}
