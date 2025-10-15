using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FootballTCPServer.Models;
using Microsoft.EntityFrameworkCore;

//Удачи утром разобраться что за фигню я тут написал
namespace FootballTCPServer
{
    internal class MyTCPServer
    {
        private readonly int _PORT;
        private TcpListener _server;

        public MyTCPServer(int port)
        {
            _PORT = port;
            _server = new TcpListener(_PORT);
        }

        //Запускаем сервер
        public async Task StartServer()
        {
            _server.Start();
            Console.WriteLine("Server started");
            while (true)
            {
                TcpClient client = await _server.AcceptTcpClientAsync();
                _ = HandlClient(client);
            }
        }

        public async Task HandlClient(TcpClient client)
        {
            try
            {
                Stream stream = client.GetStream();
                Console.WriteLine("Client conected");
                while (true)
                {
                    MessegFormat req = await GetMessegAsync(stream); // получаем строку в виде json файла
                    if (req == null)
                    {
                        Console.WriteLine("Client disconnected");
                        return;
                    }

                    switch (req.Action.ToUpper())
                    {
                        case "GET": //Метод означает что пользователь хочет получить все данные определённого списка
                            
                            FootballDbContext context = new FootballDbContext();
                            string? json = string.Empty;
                            MessegFormat messeg;
                            if (req.Tabel == "Teams") // если пользователь хочет получить список команд
                            {
                                IEnumerable<FootballTeamsEntity> teams = await context.Teams.ToListAsync();

                                foreach (var team in teams)
                                {
                                    
                                    team.Logo = SerializeImg(team.Logo); // превращаем в строку чтоб нормально сериализовать
                                }
                                json = JsonSerializer.Serialize(teams);
                            }
                            else if (req.Tabel == "Players") // Хочет получить всех членов команды
                            {
                                if (req.Messeg != "-100")
                                {
                                    var team = await context.Teams
                                    .Include(t => t.players).FirstOrDefaultAsync(t => t.Id == Convert.ToInt32(req.Messeg));
                                    IEnumerable<FootballPlayerEntity> players = team.players;
                                    json = JsonSerializer.Serialize(players);
                                }
                                else
                                {
                                    FootballPlayerEntity secretPlayer = new FootballPlayerEntity
                                    {
                                        Id = -200,
                                        Name = "!@$@!%%^",
                                        Secondname = "&**?@#%??",
                                        Age = -2000,
                                        Description = "Спасибо за помощь в создании проекта!!"
                                    };
                                    FootballPlayerEntity secretPlayer2 = new FootballPlayerEntity
                                    {
                                        Id = -20,
                                        Name = "Night Misha",
                                        Secondname = "Night Gladkov",
                                        Age = 16,
                                        Description = "Спасибо за помощь в создании проекта!!!"
                                    };
                                    List<FootballPlayerEntity> secretList = new List<FootballPlayerEntity>();
                                    secretList.Add(secretPlayer);
                                    secretList.Add(secretPlayer2);
                                    json = JsonSerializer.Serialize<IEnumerable<FootballPlayerEntity>>(secretList);
                                }
                            }
                            else
                            {
                                messeg = null;
                                await SendMessegAsync(stream, messeg);
                                break;
                            }

                            messeg = new MessegFormat
                            {
                                Action = "SET",
                                Tabel = req.Tabel,
                                Messeg = json
                            };

                            await SendMessegAsync(stream, messeg);
                            break;


                        case "SEARCH": //хочет найти что то по имени
                            if(req.Messeg.ToUpper() != "GREEN MAN")
                            {
                                FootballDbContext sContext = new FootballDbContext();
                                IEnumerable<FootballTeamsEntity> sTeams = await sContext.Teams
                                    .Include(t => t.players)
                                    .Where(t => t.players
                                    .Any(p => (p.Name.Contains(req.Messeg)) || (p.Secondname.Contains(req.Messeg))))
                                    .ToListAsync();
                                MessegFormat sMesseg = new MessegFormat
                                {
                                    Action = "SET",
                                    Tabel = req.Tabel,
                                };
                                foreach (var steam in sTeams)
                                {

                                    steam.Logo = SerializeImg(steam.Logo); // превращаем в строку чтоб нормально сериализовать
                                }
                                sMesseg.Messeg = JsonSerializer.Serialize(sTeams);
                                await SendMessegAsync(stream, sMesseg);
                            }
                            else
                            {
                                var secret = new List<FootballTeamsEntity>();
                                secret.Add(new FootballTeamsEntity
                                {
                                    Id = -100,
                                    Name = "Green men",
                                    Land = "!@$@#%$#^$%",
                                    Logo = SerializeImg("GreenMan.png"),
                                    PlayersCount = 3
                                });
                                MessegFormat secretMesseg = new MessegFormat
                                {
                                    Action = "SET",
                                    Tabel = req.Tabel,
                                    Messeg = JsonSerializer.Serialize<IEnumerable<FootballTeamsEntity>>(secret)
                                };
                                await SendMessegAsync(stream, secretMesseg);
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }
        private static string SerializeImg(string path)
        {
            string logoPath = Path.Combine("TeamsLogos", path);    //ищем картинку
            if (!File.Exists(logoPath))
            {
                return string.Empty;

            }
            byte[] buffer = File.ReadAllBytes(logoPath);
            return Convert.ToBase64String(buffer);
        }
        private async Task<MessegFormat> GetMessegAsync(Stream stream)
        {
            try
            {
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string json =  Encoding.UTF8.GetString(buffer, 0, bytesRead);// получаем json строку на вход
                if(json == string.Empty)
                {
                    return null;
                }
                return JsonSerializer.Deserialize<MessegFormat>(json);//парсим строку до читабельного вида
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        private async Task SendMessegAsync(Stream stream, MessegFormat messeg)
        {
            try
            {
                string json = JsonSerializer.Serialize(messeg);
                byte[] data = Encoding.UTF8.GetBytes(json);

                // 1. Отправляем длину сообщения (4 байта)
                byte[] lengthPrefix = BitConverter.GetBytes(data.Length);
                await stream.WriteAsync(lengthPrefix, 0, lengthPrefix.Length);

                // 2. Отправляем данные
                await stream.WriteAsync(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


        }
    }

    
}
