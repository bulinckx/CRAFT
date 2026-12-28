using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
//using static System.Runtime.InteropServices.JavaScript.JSType;
using System;

namespace CRAFT
{
    public class Savegame
    {

        [DisallowNull]
        public String OriginalfileName { get; set; }

        [DisallowNull]
        public String[] RawChunks { get; set; }

        [DisallowNull]
        public ChunkTerraToken ChunkTerraToken { get; set; }

        [DisallowNull]
        public ChunkPlanet ChunkPlanet { get; set; }

        [DisallowNull]
        public ChunkPlayer ChunkPlayer { get; set; }

        [DisallowNull]
        public ChunkGobjects ChunkGobjects { get; set; }

        [DisallowNull]
        public ChunkWobjects ChunkWobjects { get; set; }

        [DisallowNull]
        public ChunkFooter ChunkFooter { get; set; }

        [DisallowNull]
        public ChunkMessage ChunkMessage { get; set; }

        [DisallowNull]
        public ChunkStoryEvent ChunkStoryEvent { get; set; }

        [DisallowNull]
        public ChunkSaveDisplay ChunkSaveDisplay { get; set; }

        [DisallowNull]
        public ChunkLayer ChunkLayer { get; set; }

        public Savegame(String fileName, String rawChunks)
        {
            this.OriginalfileName = fileName;
            Dez(rawChunks);
        }

        public void Dez(String rawChunk)
        {
            String chunkname = "General";
            try
            {
                this.RawChunks = rawChunk.Split('@');
                chunkname = "TerraToken";
                this.ChunkTerraToken = ChunkTerraToken.Dez(this.RawChunks[0]);
                chunkname = "Planet";
                this.ChunkPlanet = ChunkPlanet.Dez(this.RawChunks[1]);
                chunkname = "Player";
                this.ChunkPlayer = ChunkPlayer.Dez(this.RawChunks[2]);
                chunkname = "Gobjects";
                this.ChunkGobjects = new ChunkGobjects(this.RawChunks[3]);
                chunkname = "Wobjects";
                this.ChunkWobjects = new ChunkWobjects(this.RawChunks[4]);
                chunkname = "Footer";
                this.ChunkFooter = ChunkFooter.Dez(this.RawChunks[5]);
                chunkname = "Message";
                this.ChunkMessage = new ChunkMessage(this.RawChunks[6]);
                chunkname = "StoryEvent";
                this.ChunkStoryEvent = new ChunkStoryEvent(this.RawChunks[7]);
                chunkname = "SaveDisplay";
                this.ChunkSaveDisplay = ChunkSaveDisplay.Dez(this.RawChunks[8]);
                chunkname = "Layer";
                this.ChunkLayer = new ChunkLayer(this.RawChunks[9]);
            }
            catch (Exception ex)
            {
                throw new Exception($"Fail to deserialize the save game file. Error:{ex.Message}. At chunk:{chunkname}");
            }
        }

        public String Zes()
        {
            String ending = "\r@\r";
            String json = "\r";
            json += this.ChunkTerraToken.Zes() + ending;
            json += this.ChunkPlanet.Zes() + ending;
            json += this.ChunkPlayer.Zes() + ending;
            json += this.ChunkGobjects.Zes() + ending;
            json += this.ChunkWobjects.Zes() + ending;
            json += this.ChunkFooter.Zes() + ending;
            json += this.ChunkMessage.Zes() + ending;
            json += this.ChunkStoryEvent.Zes() + ending;
            json += this.ChunkSaveDisplay.Zes() + ending;
            json += this.ChunkLayer.Zes() + ending;
            json += "\r@";

            return json;
        }
    }

    public class ChunkTerraToken
    {
        [JsonPropertyName("terraTokens")]
        public Int16 TerraTokens { get; set; }

        [JsonPropertyName("allTimeTerraTokens")]
        public Int16 AllTimeTerraTokens { get; set; }

        [JsonPropertyName("unlockedGroups")]
        public String UnlockedGroups { get; set; }

        [JsonPropertyName("openedInstanceSeed")]
        public Int64 OpenedInstanceSeed { get; set; }

        [JsonPropertyName("openedInstanceTimeLeft")]
        public Int64 OpenedInstanceTimeLeft { get; set; }

        public static ChunkTerraToken Dez(String rawChunk)
        {
            ChunkTerraToken ctt = JsonSerializer.Deserialize<ChunkTerraToken>(rawChunk);
            return ctt;
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String json = JsonSerializer.Serialize<ChunkTerraToken>(this, options);
            return json;
        }
    }

    public class ChunkPlanet
    {
        [JsonPropertyName("planetId")]
        public String PlanetId { get; set; }

        [JsonPropertyName("unitOxygenLevel")]
        public Double UnitOxygenLevel { get; set; }

        [JsonPropertyName("unitHeatLevel")]
        public Double UnitHeatLevel { get; set; }

        [JsonPropertyName("unitPressureLevel")]
        public Double UnitPressureLevel { get; set; }

        [JsonPropertyName("unitPlantsLevel")]
        public Double UnitPlantsLevel { get; set; }

        [JsonPropertyName("unitInsectsLevel")]
        public Double UnitInsectsLevel { get; set; }

        [JsonPropertyName("unitAnimalsLevel")]
        public Double UnitAnimalsLevel { get; set; }

        [JsonPropertyName("unitPurificationLevel")]
        public Double UnitPurificationLevel { get; set; }

        public static ChunkPlanet Dez(String rawChunk)
        {
            ChunkPlanet cp = JsonSerializer.Deserialize<ChunkPlanet>(rawChunk);
            return cp;
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String json = JsonSerializer.Serialize<ChunkPlanet>(this, options);
            return json;
        }
    }

    public class Position
    {
        private Double Parse(String val)
        {
            Double _x = 0;
            if (Double.TryParse(val.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out _x))
                return _x;
            else
                throw new Exception($"{val} is not a valid float number!");
        }

        public Position(String xyz)
        {
            Dez(xyz);
        }

        public void Dez(String xyz)
        {
            var values = xyz.Split(',');
            if (values.Length < 3)
                throw new Exception($"{xyz} is not a valid position in the XYZ axis!");

            this.x = this.Parse(values[0]);
            this.y = this.Parse(values[1]);
            this.z = this.Parse(values[2]);
        }

        public String Zes()
        {
            return String.Create(CultureInfo.InvariantCulture, $"{this.x:F2},{this.y:F2},{this.z:F2}");
        }

        public String Update(String _x, String _y, String _z)
        {
            this.x = Parse(_x);
            this.y = Parse(_y);
            this.z = Parse(_z);

            return this.Zes();
        }

        public Double x { get; set; }
        public Double y { get; set; }
        public Double z { get; set; }
    }

    public class ChunkPlayer
    {
        [JsonPropertyName("name")]
        public String Name { get; set; }

        [JsonPropertyName("inventoryId")]
        public Int64 InventoryId { get; set; }

        [JsonPropertyName("equipmentId")]
        public Int64 EquipmentId { get; set; }

        [JsonPropertyName("playerPosition")]
        public String PlayerPosition { get; set; }

        [JsonIgnore]
        public Position _PlayerPosition
        {
            get { return new Position(PlayerPosition); }
            set { PlayerPosition = this.Zes(); }
        }

        [JsonPropertyName("playerRotation")]
        public String PlayerRotation { get; set; }

        [JsonPropertyName("playerGaugeOxygen")]
        public Double PlayerGaugeOxygen { get; set; }

        [JsonPropertyName("playerGaugeThirst")]
        public Double PlayerGaugeThirst { get; set; }

        [JsonPropertyName("playerGaugeHealth")]
        public Double PlayerGaugeHealth { get; set; }

        [JsonPropertyName("playerGaugeToxic")]
        public Double PlayerGaugeToxic { get; set; }

        [JsonPropertyName("host")]
        public Boolean Host { get; set; }

        [JsonPropertyName("planetId")]
        public String PlanetId { get; set; }

        public static ChunkPlayer Dez(String rawChunk)
        {
            ChunkPlayer cp = JsonSerializer.Deserialize<ChunkPlayer>(rawChunk);
            return cp;
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };
            String json = JsonSerializer.Serialize<ChunkPlayer>(this, options);
            return json;
        }

        public void Cheat(Boolean cheat, String _x, String _y, String _z)
        {
            this.PlayerPosition = this._PlayerPosition.Update(_x, _y, _z);
            if (cheat)
            {
                this.PlayerGaugeOxygen = 999.0;
                this.PlayerGaugeThirst = 999.0;
                this.PlayerGaugeHealth = 999.0;
                this.PlayerGaugeToxic = 0.0;
            }
        }
    }

    public class ChunkGobjects
    {
        public IList<Gobjects> Gids { get; set; }
        public IList<Gobjects> Containers { get; set; }

        public ChunkGobjects(String rawChunk)
        {
            Dez(rawChunk);
        }

        public void Dez(String rawChunk)
        {
            Gids = new List<Gobjects>();
            Containers = new List<Gobjects>();

            var gobs = rawChunk.Split('|');
            foreach (var json in gobs)
            {
                Gobjects gb = JsonSerializer.Deserialize<Gobjects>(json);
                if (gb.IsContainer(true))
                    Containers.Add(gb);
                Gids.Add(gb);
            }
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String ending = "|\n";
            String json = String.Empty;
            foreach (Gobjects gb in Gids)
            {
                if (!String.IsNullOrEmpty(json))
                    json += ending;
                json += JsonSerializer.Serialize<Gobjects>(gb, options);
            }
            return json;
        }

        public List<Gobjects> GetGobjects(List<Int64> ids)
        {
            return Gids.Where(g => ids.Contains(g.Id)).ToList();
        }
    }

    public class Gobjects
    {
        String[] validContainers = ["Container1", "Container2", "Container3", "Container4", "Container5"];

        [JsonPropertyName("id")]
        public Int64 Id { get; set; }

        [JsonPropertyName("gId")]
        public String Gid { get; set; }

        [JsonPropertyName("liId")]
        public Int64? LiId { get; set; }

        [JsonPropertyName("pos")]
        public String Pos { get; set; }

        [JsonPropertyName("rot")]
        public String Rot { get; set; }

        [JsonPropertyName("planet")]
        public Int64? Planet { get; set; }

        [JsonPropertyName("text")]
        public String Text { get; set; }

        [JsonPropertyName("pnls")]
        public String Pnls { get; set; }

        [JsonPropertyName("grwth")]
        public Int64? Grwth { get; set; }

        public Boolean IsContainer(Boolean hasName)
        {
            if (String.IsNullOrEmpty(Gid))
                return false;
            else
                if (LiId == null || !validContainers.Contains(Gid))
                    return false;
                else
                    if (hasName)
                        return !String.IsNullOrEmpty(Text);
                    else return true;
        }

        public Boolean IsNamed(String name)
        {
            if (String.IsNullOrEmpty(Text))
                return false;
            else
                return name.ToUpper().Equals(Text.ToUpper());
        }
    }

    public class ChunkWobjects
    {
        public IList<Wobjects> Wids { get; set; }

        public ChunkWobjects(String rawChunk)
        {
            Dez(rawChunk);
        }

        public void Dez(String rawChunk)
        {
            Wids = new List<Wobjects>();

            var gobs = rawChunk.Split('|');
            foreach (var json in gobs)
            {
                Wobjects gb = JsonSerializer.Deserialize<Wobjects>(json);
                gb.Dez();
                Wids.Add(gb);
            }
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String ending = "|\n";
            String json = String.Empty;
            foreach (Wobjects wd in Wids)
            {
                if (!String.IsNullOrEmpty(json))
                    json += ending;
                json += JsonSerializer.Serialize<Wobjects>(wd, options);
            }
            return json;
        }

        public List<Int64> GetWoids(List<Int64> ids)
        {
            List<Int64> woids = new List<Int64>();
            foreach (Wobjects wobj in Wids)
            {
                if (ids.Contains(wobj.Id))
                    woids.AddRange(wobj._woIds);
            }

            return woids;
        }

        public void AddWoids(Int64 id, List<Int64> woids)
        {
            Wobjects wobj = Wids.FirstOrDefault(w => w.Id == id);
            wobj._woIds.AddRange(woids);
            if (wobj.Size < wobj._woIds.Count)
                wobj.Size = wobj._woIds.Count;
            wobj.Zes();
        }

        public void RemoveWoids(Int64 id, List<Int64> woids)
        {
            Wobjects wobj = Wids.FirstOrDefault(w => w.Id == id);

            foreach (Int64 w in woids)
            {
                wobj._woIds.Remove(w);
            }

            wobj.Zes();
        }
    }

    public class Wobjects
    {
        [JsonPropertyName("id")]
        public Int64 Id { get; set; }

        [JsonPropertyName("woIds")]
        public String WoIds { get; set; }

        [JsonIgnore]
        public List<Int64> _woIds { get; set; }

        [JsonPropertyName("size")]
        public Int64 Size { get; set; }

        public void Dez()
        {
            if (String.IsNullOrEmpty(WoIds))
                return;

            String[] woids = WoIds.Split(",");
            if (woids.Any())
            {
                _woIds = new List<Int64>();

                foreach (var w in woids)
                {
                    Int64 t = 0;
                    if (Int64.TryParse(w, out t))
                    {
                        _woIds.Add(t);
                    }
                }
            }
        }

        public void Zes()
        {
            WoIds = String.Empty;

            foreach (var w in _woIds)
            {
                if (!String.IsNullOrEmpty(WoIds))
                    WoIds += ",";
                WoIds += w.ToString();
            }
        }
    }

    public class ChunkFooter
    {
        [JsonPropertyName("craftedObjects")]
        public Int64 CraftedObjects { get; set; }

        [JsonPropertyName("totalSaveFileLoad")]
        public Int64 TotalSaveFileLoad { get; set; }

        [JsonPropertyName("totalSaveFileTime")]
        public Int64 TotalSaveFileTime { get; set; }

        public static ChunkFooter Dez(String rawChunk)
        {
            ChunkFooter cf = JsonSerializer.Deserialize<ChunkFooter>(rawChunk);
            return cf;
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String json = JsonSerializer.Serialize<ChunkFooter>(this, options);
            return json;
        }
    }

    public class ChunkMessage
    {
        public List<Message> Messages { get; set; }

        public ChunkMessage(String rawChunk)
        {
            Dez(rawChunk);
        }

        public void Dez(String rawChunk)
        {
            Messages = new List<Message>();

            var sms = rawChunk.Split('|');
            foreach (var json in sms)
            {
                Message mes = JsonSerializer.Deserialize<Message>(json);
                Messages.Add(mes);
            }
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            String json = String.Empty;
            String ending = "|\n";
            foreach (Message mes in Messages)
            {
                if (!String.IsNullOrEmpty(json))
                    json += ending;
                json += JsonSerializer.Serialize<Message>(mes, options);
            }
            return json;
        }
    }

    public class Message
    {
        [JsonPropertyName("stringId")]
        public String StringId { get; set; }

        [JsonPropertyName("isRead")]
        public Boolean IsRead { get; set; }
    }

    public class ChunkStoryEvent
    {
        public List<StoryEvent> StoryEvents { get; set; }

        public ChunkStoryEvent(String rawChunk)
        {
            Dez(rawChunk);
        }

        public void Dez(String rawChunk)
        {
            StoryEvents = new List<StoryEvent>();

            var ses = rawChunk.Split('|');
            foreach (var json in ses)
            {
                StoryEvent se = JsonSerializer.Deserialize<StoryEvent>(json);
                StoryEvents.Add(se);
            }
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String json = String.Empty;
            String ending = "|\n";
            foreach (StoryEvent se in StoryEvents)
            {
                if (!String.IsNullOrEmpty(json))
                    json += ending;
                json += JsonSerializer.Serialize<StoryEvent>(se, options);
            }
            return json;
        }
    }

    public class StoryEvent
    {
        [JsonPropertyName("stringId")]
        public String StringId { get; set; }
    }

    public class ChunkSaveDisplay
    {
        [JsonPropertyName("saveDisplayName")]
        public String SaveDisplayName { get; set; }

        [JsonPropertyName("planetId")]
        public String PlanetId { get; set; }

        [JsonPropertyName("unlockedSpaceTrading")]
        public Boolean UnlockedSpaceTrading { get; set; }

        [JsonPropertyName("unlockedOreExtrators")]
        public Boolean UnlockedOreExtrators { get; set; }

        [JsonPropertyName("unlockedTeleporters")]
        public Boolean UnlockedTeleporters { get; set; }

        [JsonPropertyName("unlockedDrones")]
        public Boolean UnlockedDrones { get; set; }

        [JsonPropertyName("unlockedAutocrafter")]
        public Boolean UnlockedAutocrafter { get; set; }

        [JsonPropertyName("unlockedEverything")]
        public Boolean UnlockedEverything { get; set; }

        [JsonPropertyName("freeCraft")]
        public Boolean FreeCraft { get; set; }

        [JsonPropertyName("preInterplanetarySave")]
        public Boolean PreInterplanetarySave { get; set; }

        [JsonPropertyName("randomizeMineables")]
        public Boolean RandomizeMineables { get; set; }

        [JsonPropertyName("modifierTerraformationPace")]
        public Double ModifierTerraformationPace { get; set; }

        [JsonPropertyName("modifierPowerConsumption")]
        public Double ModifierPowerConsumption { get; set; }

        [JsonPropertyName("modifierGaugeDrain")]
        public Double ModifierGaugeDrain { get; set; }

        [JsonPropertyName("modifierMeteoOccurence")]
        public Double ModifierMeteoOccurence { get; set; }

        [JsonPropertyName("modifierMultiplayerTerraformationFactor")]
        public Double ModifierMultiplayerTerraformationFactor { get; set; }

        [JsonPropertyName("mode")]
        public String Mode { get; set; }

        [JsonPropertyName("dyingConsequencesLabel")]
        public String DyingConsequencesLabel { get; set; }

        [JsonPropertyName("startLocationLabel")]
        public String StartLocationLabel { get; set; }

        [JsonPropertyName("worldSeed")]
        public Int64 WorldSeed { get; set; }

        [JsonPropertyName("hasPlayedIntro")]
        public Boolean HasPlayedIntro { get; set; }

        [JsonPropertyName("gameStartLocation")]
        public String GameStartLocation { get; set; }

        public static ChunkSaveDisplay Dez(String rawChunk)
        {
            ChunkSaveDisplay csd = JsonSerializer.Deserialize<ChunkSaveDisplay>(rawChunk);
            return csd;
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String json = JsonSerializer.Serialize<ChunkSaveDisplay>(this, options);
            return json;
        }
    }

    public class ChunkLayer
    {
        public List<Layer> Layers { get; set; }

        public ChunkLayer(String rawChunk)
        {
            Dez(rawChunk);
        }

        public void Dez(String rawChunk)
        {
            Layers = new List<Layer>();

            var lys = rawChunk.Split('|');
            foreach (var json in lys)
            {
                Layer ly = JsonSerializer.Deserialize<Layer>(json);
                Layers.Add(ly);
            }
        }

        public String Zes()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            String json = String.Empty;
            String ending = "|\n";
            foreach (Layer ly in Layers)
            {
                if (!String.IsNullOrEmpty(json))
                    json += ending;
                json += JsonSerializer.Serialize<Layer>(ly, options);
            }
            return json;
        }
    }

    public class Layer
    {
        [JsonPropertyName("layerId")]
        public String LayerId { get; set; }

        [JsonPropertyName("planet")]
        public Int64 Planet { get; set; }

        [JsonPropertyName("colorBase")]
        public String ColorBase { get; set; }

        [JsonPropertyName("colorCustom")]
        public String ColorCustom { get; set; }

        [JsonPropertyName("colorBaseLerp")]
        public Double ColorBaseLerp { get; set; }

        [JsonPropertyName("colorCustomLerp")]
        public Double ColorCustomLerp { get; set; }
    }
}