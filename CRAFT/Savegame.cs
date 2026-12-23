using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CRAFT
{
    public class Savegame
    {
        [DisallowNull]
        public String[] RawChunks { get; set; }
        public ChunkTerraToken ChunkTerraToken { get; set; }
        public ChunkPlanet ChunkPlanet { get; set; }
        public ChunkPlayer ChunkPlayer { get; set; }
        public ChunkGobjects ChunkGobjects { get; set; }

        public Savegame(String rawChunks)
        {
            Dez(rawChunks);
        }

        public void Dez(String rawChunk)
        {
            this.RawChunks = rawChunk.Split('@');
            this.ChunkTerraToken = ChunkTerraToken.Dez(this.RawChunks[0]);
            this.ChunkPlanet = ChunkPlanet.Dez(this.RawChunks[1]);
            this.ChunkPlayer = ChunkPlayer.Dez(this.RawChunks[2]);
            this.ChunkGobjects = new ChunkGobjects(this.RawChunks[3]);
        }
    }
    
    public class ChunkTerraToken
    {
        [JsonPropertyName("terraTokens")]
        public Int16 TerraTokens { get; set; }


        public static ChunkTerraToken Dez(String rawChunk)
        {
            ChunkTerraToken ctt = JsonSerializer.Deserialize<ChunkTerraToken>(rawChunk);
            return ctt;
        }
    }

    public class ChunkPlanet
    {
        [JsonPropertyName("planetId")]
        public String PlanetId { get; set; }

        public static ChunkPlanet Dez(String rawChunk)
        {
            ChunkPlanet cp = JsonSerializer.Deserialize<ChunkPlanet>(rawChunk);
            return cp;
        }
    }

    public class ChunkPlayer
    {
        [JsonPropertyName("name")]
        public String Name { get; set; }
        public static ChunkPlayer Dez(String rawChunk)
        {
            ChunkPlayer cp = JsonSerializer.Deserialize<ChunkPlayer>(rawChunk);
            return cp;
        }
    }

    public class ChunkGobjects
    {
        public IList<Gobjects> gids { get; set; }

        public ChunkGobjects(String rawChunk)
        {
            Dez(rawChunk);
        }

        public void Dez(String rawChunk)
        {
            gids = new List<Gobjects>();

            var gobs = rawChunk.Split('|');
            foreach (var json in gobs)
            {
                Gobjects gb = JsonSerializer.Deserialize<Gobjects>(json);
                gids.Add(gb);
            }
        }
    }

    public class Gobjects
    {
        [JsonPropertyName("id")]
        public Int64 Id { get; set; }

        [JsonPropertyName("gId")]
        public String Gid { get; set; }

        [JsonPropertyName("liId")]
        public Int64? LiId { get; set; }

        [JsonPropertyName("text")]
        public String Text { get; set; }

        public Boolean IsContainer()
        {
            String[] validContainers = ["Container1", "Container2", "Container3", "Container4", "Container5"];

            if (String.IsNullOrEmpty(Gid))
                return false;
            else
                return LiId != null && validContainers.Contains(Gid);
        }

        public Boolean IsNamed(String name)
        {
            if (String.IsNullOrEmpty(Text))
                return false;
            else
                return name.ToUpper().Equals(Text.ToUpper());
        }
    }
}