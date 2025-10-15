using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FootballTCPServer;

namespace FootballTCPClient
{
    internal class MyTCPClient
    {
        private const int _PORT = 5000;
        private const string _IP = "127.0.0.1";
        private TcpClient client;
        private Stream stream;

        public MyTCPClient()
        {
            try
            {
                client = new TcpClient("127.0.0.1", _PORT);
                stream = client.GetStream();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public async Task SendMessegAsync(MessegFormat messeg)
        {
            try
            {
                string json = JsonSerializer.Serialize(messeg);
                byte[] buffer = Encoding.UTF8.GetBytes(json);
                stream.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public async Task<MessegFormat> GetMessegAsync()
        {
            try
            {
                // 1. Читаем 4 байта длины
                byte[] lengthBuffer = new byte[4];
                int read = await stream.ReadAsync(lengthBuffer, 0, 4);
                if (read < 4) return null; // ошибка соединения
                int length = BitConverter.ToInt32(lengthBuffer, 0);

                // 2. Читаем само сообщение
                byte[] buffer = new byte[length];
                int totalRead = 0;
                while (totalRead < length)
                {
                    int bytesRead = await stream.ReadAsync(buffer, totalRead, length - totalRead);
                    if (bytesRead == 0) return null; // соединение закрыто
                    totalRead += bytesRead;
                }

                string json = Encoding.UTF8.GetString(buffer);
                return JsonSerializer.Deserialize<MessegFormat>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }
    }
}
