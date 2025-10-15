using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FootballTCPServer.Models
{
    internal class FootballTeamsEntity
    {
        public int Id { get; set; }
        public int PlayersCount { get; set; }
        public string Land {  get; set; } = string.Empty;
        public string Logo { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        [JsonIgnore]
        public List<FootballPlayerEntity> players { get; set; } = new List<FootballPlayerEntity>();

        public FootballTeamsEntity() { }
        
    }
}
