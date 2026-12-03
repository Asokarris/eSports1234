using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eSports.Classes
{
    internal class MatchLayoutPresets
    {
        public static MatchLayout ForGame(string game)
        {
            if (!string.IsNullOrEmpty(game) && game.IndexOf("Rocket", StringComparison.OrdinalIgnoreCase) >= 0)
                return RocketLeague();
            return Cs2();
        }

        public static MatchLayout Cs2()
        {
            MatchLayout layout = new MatchLayout();
            layout.Name = "CS2";
            layout.Type = "Rounds";
            layout.Stats.Add(new Stats("Kills"));
            layout.Stats.Add(new Stats("Deaths"));
            layout.Stats.Add(new Stats("Assists"));
            return layout;
        }

        public static MatchLayout RocketLeague()
        {
            MatchLayout layout = new MatchLayout();
            layout.Name = "Rocket League";
            layout.Type = "Goals";
            layout.Stats.Add(new Stats("Goals"));
            layout.Stats.Add(new Stats("Assists"));
            layout.Stats.Add(new Stats("Saves"));
            return layout;
        }
    }
}
