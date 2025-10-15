
using Microsoft.EntityFrameworkCore;

namespace FootballTCPServer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            
            MyTCPServer server = new MyTCPServer(5000);
            await server.StartServer();
        }
    }
}
