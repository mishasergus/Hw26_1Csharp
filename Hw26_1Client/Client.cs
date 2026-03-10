using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Hw26_1Client
{
    internal class Client
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Socket sender = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Dgram,
                ProtocolType.Udp);

            IPEndPoint endpoint = new IPEndPoint(
                IPAddress.Parse("127.0.0.1"),
                5000);

            while (true)
            {
                string listOfProd = "";
                string text = "";
                while (text != "exit")
                {
                    text = Console.ReadLine();
                    if (text == "exit") break;
                    listOfProd += text.ToLower() + "|";
                }
                byte[] data = Encoding.UTF8.GetBytes(listOfProd);
                sender.SendTo(data, endpoint);

                EndPoint remoteendpoint = new IPEndPoint(
                    IPAddress.Any,
                    0);
                byte[] buffer = new byte[4096];
                int size = sender.ReceiveFrom(buffer, ref remoteendpoint);
                text = Encoding.UTF8.GetString(buffer, 0, size);
                Console.WriteLine(text);
            }
        }
    }
}
