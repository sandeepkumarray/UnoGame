using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnoGame.Desktop.Model
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public int Level { get; set; }
        public int Experience { get; set; }
        public int GamesPlayed { get; set; }
        public int GamesWon { get; set; }

        public int ExperienceToNextLevel => Level * 100;
        public double WinRate => GamesPlayed > 0 ? (double)GamesWon / GamesPlayed * 100 : 0;
    }
}
