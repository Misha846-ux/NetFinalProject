using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballTCPServer
{
    [Serializable]
    internal class MessegFormat
    {
        public string Action { get; set; }
        public string Tabel { get; set; }
        public string Messeg {  get; set; }

        
    }
}
