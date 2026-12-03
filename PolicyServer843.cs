using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

// Standalone ultra-lightweight Flash Socket Master Policy Server (TCP port 843)
class PolicyServer843
{
    static readonly byte[] PolicyBytes = Encoding.UTF8.GetBytes(
        "<?xml version=\"1.0\"?><!DOCTYPE cross-domain-policy SYSTEM \"http://www.adobe.com/xml/dtds/cross-domain-policy.dtd\">" +
        "<cross-domain-policy><site-control permitted-cross-domain-policies=\"all\" /><allow-access-from domain=\"*\" to-ports=\"*\" /></cross-domain-policy>\0");

    static void Main()
    {
        var listener = new TcpListener(IPAddress.Any, 843);
        listener.Start();
        Console.WriteLine("[Policy843] Listening on 0.0.0.0:843...");
        while (true)
        {
            var client = listener.AcceptTcpClient();
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    using (client)
                    {
                        client.ReceiveTimeout = 2000;
                        client.SendTimeout = 2000;
                        var stream = client.GetStream();
                        byte[] buf = new byte[128];
                        int n = stream.Read(buf, 0, buf.Length);
                        Console.WriteLine("[Policy843] {0} -> {1} bytes", client.Client.RemoteEndPoint, n);
                        stream.Write(PolicyBytes, 0, PolicyBytes.Length);
                        stream.Flush();
                    }
                }
                catch { }
            });
        }
    }
}
