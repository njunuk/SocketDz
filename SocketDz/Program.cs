using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    private static void SendHttpRequest(string site, Uri? uri = null, int port = 80)
    {
        uri ??= new Uri(site);

        // Proper HTTP/1.1 request
        string request =
            $"GET {uri.PathAndQuery} HTTP/1.1\r\n" +
            $"Host: {uri.Host}\r\n" +
            "Connection: close\r\n" +
            "\r\n";

        byte[] requestBytes = Encoding.UTF8.GetBytes(request);

        // Resolve host
        IPAddress[] addresses = Dns.GetHostAddresses(uri.Host);

        using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.Connect(addresses[0], port);

        // Send all bytes
        int totalSent = 0;
        while (totalSent < requestBytes.Length)
        {
            totalSent += socket.Send(requestBytes, totalSent, requestBytes.Length - totalSent, SocketFlags.None);
        }

        // Receive response
        byte[] buffer = new byte[4096];

        while (true)
        {
            int received = socket.Receive(buffer);
            if (received == 0) break;

            Console.Write(Encoding.UTF8.GetString(buffer, 0, received));
        }
    }

    static void Main()
    {
        Console.WriteLine("Input http site adress ( example: http://httpforever.com/ ): ");
        string site = Console.ReadLine();
        SendHttpRequest(site);
    }
}