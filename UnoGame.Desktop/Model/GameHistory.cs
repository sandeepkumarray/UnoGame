using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnoGame.Desktop.Model
{
    public class GameHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Mode { get; set; } = "";
        public string Difficulty { get; set; } = "";
        public int Players { get; set; }
        public string Result { get; set; } = "";
        public int DurationSeconds { get; set; }
        public DateTime PlayedAt { get; set; }
    }
}
