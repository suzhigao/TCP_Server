using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TCP_Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This is TCP Server!");
            Socket server_socket = new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, 8888);

            server_socket.Bind(localEndPoint);
            server_socket.Listen(10);
            Console.WriteLine("服务器已启动，等待客户端连接");

            while (true)
            {
                _ = Task.Run(async () =>
                {
                    try
                    {

                        Socket handler = await server_socket.AcceptAsync();
                        Console.WriteLine("客户端已连接！");

                        byte[] buffer = new byte[1024];
                        int received = await handler.ReceiveAsync(buffer, SocketFlags.None);
                        Console.WriteLine(received.ToString());
                        string receiveMessage = Encoding.UTF8.GetString(buffer, 0, received);
                        Console.WriteLine($"收到客户端的消息：{receiveMessage}");

                        var respone = "消息已收到"u8.ToArray();
                        await handler.SendAsync(respone, SocketFlags.None);

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                    finally
                    {
                        server_socket.Shutdown(SocketShutdown.Both);
                        server_socket.Close();
                    }
                });

            }

        }
    }
}
