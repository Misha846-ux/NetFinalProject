using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FootballTCPServer.Models
{
    internal class FootballPlayerEntity
    {
        public int Id { get; set; }
        public int Age { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Secondname { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
        public int TeamId {  get; set; }

        [JsonIgnore]
        public FootballTeamsEntity team { get; set; } = new FootballTeamsEntity();
        public FootballPlayerEntity() { }
    }
}
