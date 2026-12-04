using System;
using System.IO;
using System.IO.Ports;
using System.Threading;

class Program
{
    static void Main()
    {
        const string PortName = "/tmp/tty.aircraft-telemetry";
        const int BaudRate = 9600;

        while (true)
        {
            try
            {
                using SerialPort port = new SerialPort(
                    PortName,
                    BaudRate,
                    Parity.None,
                    8,
                    StopBits.One
                );

                port.NewLine = "\n";
                port.ReadTimeout = 1000;

                port.Open();

                Console.WriteLine($"Connected to {PortName}");

                while (true)
                {
                    try
                    {
                        string line = port.ReadLine();

                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            Console.WriteLine($"Received: {line}");
                        }
                    }
                    catch (TimeoutException)
                    {
                        // No complete message received.
                        // Check whether socat has removed the PTY.

                        if (!File.Exists(PortName))
                        {
                            throw new IOException("Serial device disconnected.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Disconnected: {ex.Message}");
            }

            Console.WriteLine("Reconnecting in 100 ms...");
            Thread.Sleep(100);
        }
    }
}