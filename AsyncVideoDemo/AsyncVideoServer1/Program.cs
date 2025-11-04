using AsyncVideoServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncVideoServer1
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Khong dong Async Video Server...");
            VideoServer server = new VideoServer();
            await server.StartAsync();
        }
    }
}
