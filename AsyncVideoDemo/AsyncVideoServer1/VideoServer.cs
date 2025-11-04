using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace AsyncVideoServer
{
    public class VideoServer
    {
        private const int Port = 9000;
        private const string VideoPath = "text.mp4"; // đặt file sample.mp4 cùng thư mục với .exe

        public async Task StartAsync()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, Port);
            listener.Start();
            Console.WriteLine($"📡 Server đang lắng nghe tại cổng {Port}...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                Console.WriteLine($"✅ Client đã kết nối: {client.Client.RemoteEndPoint}");
                _ = Task.Run(() => HandleClientAsync(client)); // xử lý client song song
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (NetworkStream ns = client.GetStream())
                using (FileStream fs = new FileStream(VideoPath, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[4096];
                    int bytesRead;
                    long totalSent = 0;

                    while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await ns.WriteAsync(buffer, 0, bytesRead);
                        totalSent += bytesRead;
                    }

                    Console.WriteLine($"📤 Gửi xong video ({totalSent / 1024} KB) cho client!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Lỗi khi gửi video: " + ex.Message);
            }
            finally
            {
                client.Close();
            }
        }
    }
}
