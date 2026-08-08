using DIP;

Console.WriteLine("DIP demo\n");

new WithoutDip().Run();
Console.WriteLine();

var withDip = new WithDip(new SmsMessageSender());
withDip.Run();
