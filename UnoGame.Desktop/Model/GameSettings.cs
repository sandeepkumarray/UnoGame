using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnoGame.Desktop.Model
{
    public class GameSettings
    {
        public int Id { get; set; }
        public bool SoundEnabled { get; set; }
        public double MusicVolume { get; set; }
        public double SfxVolume { get; set; }
        public string Theme { get; set; } = "Dark";
    }
}
