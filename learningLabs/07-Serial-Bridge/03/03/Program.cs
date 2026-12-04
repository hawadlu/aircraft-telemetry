using System;
using System.IO.Ports;

class Program
{
    static void Main()
    {
        // Retrieve an array of active serial port names (e.g., "COM3" or "/dev/ttyUSB0")
        string[] ports = SerialPort.GetPortNames();

        Console.WriteLine("Available Serial Ports:");
        foreach (string port in ports)
        {
            Console.WriteLine(port);
        }
    }
}