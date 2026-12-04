using System;
using System.IO.Ports;

class Program
{
    static void Main()
    {
        var ports = SerialPort.GetPortNames()
            .Concat(Directory.GetFiles("/dev", "*"))
            .Concat(Directory.GetFiles("/tmp", "tty.*"))
            .Distinct()
            .Where(p =>
                p.Contains("tty") ||
                p.Contains("cu.")
            )
            .OrderBy(p => p)
            .ToArray();

        Console.WriteLine("Available Serial Ports:");

        foreach (string port in ports)
        {
            Console.WriteLine(port);
        }
    }
}