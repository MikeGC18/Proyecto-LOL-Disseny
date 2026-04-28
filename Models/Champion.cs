using System.Reflection;

namespace test.Models
{
    public class ChampionResponse
    {
        public string Type { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public Dictionary<string, ChampionData> Data { get; set; } = new();
    }

    public class ChampionData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Blurb { get; set; } = string.Empty;

        public ImageData Image { get; set; } = new();
        public List<string> Tags { get; set; } = new();

        public InfoData Info { get; set; } = new();

        public string partype { get; set; } = string.Empty;

        public Stats Stats { get; set; } = new();
    }

    public class ImageData
    {
        public string Full { get; set; } = string.Empty; 
        public string Sprite { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
    }

    public class InfoData
    {
        public int attack { get; set; }
        public int defense { get; set; }
        public int magic { get; set; }
        public int difficulty { get; set; }
    }

    public class Stats
    {
        public double hp { get; set; }
        public double hpperlevel { get; set; }
        public double mp { get; set; }
        public double movespeed { get; set; }
        public double armor { get; set; }
        public double spellblock { get; set; }
        public double attackrange { get; set; }
        public double attackdamage { get; set; }
        public double attackspeed { get; set; }
    }
}

