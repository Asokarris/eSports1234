using eSports.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace eSports
{
    public static class DataBase
    {
        private static List<Championship> m_Championships = new List<Championship>();
        private static List<int> m_TournamentsIDs = new List<int>();
        private static List<Team> m_TeamsIDs = new List<Team>();
        private static List<Player> m_PlayersIDs = new List<Player>();
        private static List<int> m_MatchesIDs = new List<int>();
        private static List<string> m_Games = new List<string>()
        {
            "Omega Strikers",
            "CS:GO",
            "Dota 2",
            "League of Legends",
            "Valorant",
            "Overwatch"
        };


        public static List<Championship> Championships
        {
            get { return m_Championships; }
            set { m_Championships = value; } 
        }
        public static List<int> TournamentsIDs
        {
            get { return m_TournamentsIDs; }
            set { m_TournamentsIDs = value; }
        }
        public static List<Team> TeamsIDs
        {
            get { return m_TeamsIDs; }
            set { m_TeamsIDs = value; }
        }
        public static List<Player> PlayersIDs
        {
            get { return m_PlayersIDs; }
            set { m_PlayersIDs = value; }
        }
        public static List<int> MatchersIDs
        {
            get { return m_MatchesIDs; }
            set { m_MatchesIDs = value; }
        }
        public static List<string> Games
        {
            get { return m_Games; }
            set { m_Games = value; }
        }
    }

    public class ExportData
    {
        private List<Championship> m_Championships = new List<Championship>();

        public ExportData() { }

        public List<Championship> Championships
        {
            get { return m_Championships; }
            set { m_Championships = value; }
        }
    }
    public static class ImportLog
    {
        public static List<string> Skipped = new List<string>();
    }

    public class SafeListConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType
                && typeToConvert.GetGenericTypeDefinition() == typeof(List<>);
        }

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            Type itemType = typeToConvert.GetGenericArguments()[0];
            return (JsonConverter)Activator.CreateInstance(
                typeof(SafeListConverter<>).MakeGenericType(itemType));
        }
    }

    public class SafeListConverter<T> : JsonConverter<List<T>>
    {
        public override List<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("A list was expected.");

            List<T> list = new List<T>();

            using (JsonDocument document = JsonDocument.ParseValue(ref reader))
            {
                int index = 0;
                foreach (JsonElement element in document.RootElement.EnumerateArray())
                {
                    try
                    {
                        T item = element.Deserialize<T>(options);
                        if (item != null)
                            list.Add(item);
                    }
                    catch (Exception ex)
                    {
                        ImportLog.Skipped.Add(typeof(T).Name + " #" + index + ": " + ex.Message);
                    }
                    index++;
                }
            }

            return list;
        }

        public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (T item in value)
                JsonSerializer.Serialize(writer, item, options);
            writer.WriteEndArray();
        }
    }
    public static class DataTransfer
    {
        private static readonly JsonSerializerOptions ExportOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static void ExportJson(string path)
        {
            JsonImportDocument document = new JsonImportDocument();
            foreach (Championship championship in DataBase.Championships ?? new List<Championship>())
            {
                JsonImportChampionship exportedChampionship = new JsonImportChampionship
                {
                    ID = championship.ID,
                    Name = championship.Name,
                    Year = championship.Year
                };
                foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
                {
                    JsonImportTournament exportedTournament = new JsonImportTournament
                    {
                        ID = tournament.ID,
                        Name = tournament.Name,
                        Game = tournament.Game
                    };
                    foreach (Team team in tournament.Teams ?? new List<Team>())
                    {
                        JsonImportTeam exportedTeam = new JsonImportTeam
                        {
                            ID = team.ID,
                            Name = team.Name,
                            Country = team.Country
                        };
                        foreach (Player player in team.Players ?? new List<Player>())
                            exportedTeam.Players.Add(new JsonImportPlayer { ID = player.ID, Name = player.Name, NickName = player.NickName, Age = player.Age, Points = player.Points ?? new List<int>() });
                        exportedTournament.Teams.Add(exportedTeam);
                    }
                    foreach (Match match in tournament.Matchs ?? new List<Match>())
                    {
                        if (match == null || match.TeamHouse == null || match.TeamVisitor == null)
                            throw new InvalidDataException("Cannot export a match without both teams assigned.");
                        exportedTournament.Matches.Add(new JsonImportMatch
                        {
                            ID = match.ID,
                            Date = match.DateMatch,
                            TeamAID = match.TeamHouse.ID,
                            TeamBID = match.TeamVisitor.ID,
                            ResultA = match.ResultTeamHouse,
                            ResultB = match.ResultTeamVisitor
                        });
                    }
                    exportedChampionship.Tournaments.Add(exportedTournament);
                }
                document.Championships.Add(exportedChampionship);
            }

            string json = JsonSerializer.Serialize(document, ExportOptions);
            File.WriteAllText(path, json);
        }

        public static void ImportGames(string path)
        {
            if (!File.Exists(path))
                return;

            List<string> savedGames = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(path));
            if (savedGames == null)
                throw new InvalidDataException("The games file does not contain a game list.");

            foreach (string game in savedGames)
            {
                string normalizedGame = game == null ? null : game.Trim();
                if (!string.IsNullOrWhiteSpace(normalizedGame)
                    && !DataBase.Games.Exists(existing => string.Equals(existing, normalizedGame, StringComparison.OrdinalIgnoreCase)))
                    DataBase.Games.Add(normalizedGame);
            }
        }

        public static void ExportGames(string path)
        {
            string json = JsonSerializer.Serialize(DataBase.Games, ExportOptions);
            File.WriteAllText(path, json);
        }

        public static void ImportJson(string path)
        {
            JsonSerializerOptions importOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            importOptions.Converters.Add(new SafeListConverterFactory());

            ImportLog.Skipped.Clear();
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                ExportData data;
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement portugueseChampionships;
                    if (TryGetProperty(document.RootElement, "campeonatos", out portugueseChampionships))
                    {
                        JsonChampionships translated = new JsonChampionships
                        {
                            Championships = portugueseChampionships.Deserialize<List<JsonChampionship>>(importOptions)
                        };
                        data = new ExportData { Championships = ConvertJsonChampionships(translated) };
                    }
                    else if (TryGetProperty(document.RootElement, "Championships", out portugueseChampionships))
                    {
                        JsonImportDocument translated = new JsonImportDocument
                        {
                            Championships = portugueseChampionships.Deserialize<List<JsonImportChampionship>>(importOptions)
                        };
                        data = new ExportData { Championships = ConvertJsonImportDocument(translated) };
                    }
                    else
                    {
                        data = JsonSerializer.Deserialize<ExportData>(json, importOptions);
                    }
                }

                if (data == null || data.Championships == null)
                    throw new InvalidDataException("The file has no data.");

                RemoveDuplicateJsonObjects(data.Championships);
                ValidateImportedData(data.Championships);
                foreach (Championship championship in data.Championships)
                {
                    if (championship.Tournaments == null)
                        championship.Tournaments = new List<Tournament>();

                    foreach (Tournament tournament in championship.Tournaments)
                    {
                        if (tournament.Teams == null) tournament.Teams = new List<Team>();
                        if (tournament.Matchs == null) tournament.Matchs = new List<Match>();
                        if (tournament.Layout == null) tournament.Layout = MatchLayoutPresets.ForGame(tournament.Game);

                        // Matches are serialized with their own copies of the teams:
                        // re-link them to the tournament's team objects.
                        foreach (Match match in tournament.Matchs)
                        {
                            if (match.TeamHouse != null)
                                match.TeamHouse = tournament.Teams.Find(t => t.ID == match.TeamHouse.ID) ?? match.TeamHouse;
                            if (match.TeamVisitor != null)
                                match.TeamVisitor = tournament.Teams.Find(t => t.ID == match.TeamVisitor.ID) ?? match.TeamVisitor;
                        }
                    }
                }

                DataBase.Championships.Clear();
                DataBase.Championships.AddRange(data.Championships);
                RebuildRegistries();
            }
        }

        private static void RemoveDuplicateJsonObjects(List<Championship> championships)
        {
            // Mantém a primeira ocorrência de cada ID e regista duplicados para informar o utilizador.
            HashSet<int> championshipIds = new HashSet<int>();
            HashSet<int> tournamentIds = new HashSet<int>();
            HashSet<int> teamIds = new HashSet<int>();
            HashSet<int> playerIds = new HashSet<int>();
            HashSet<int> matchIds = new HashSet<int>();

            for (int championshipIndex = 0; championshipIndex < championships.Count;)
            {
                Championship championship = championships[championshipIndex];
                if (championship != null && !championshipIds.Add(championship.ID))
                {
                    ImportLog.Skipped.Add("Championship ID " + championship.ID + " was duplicated; the later championship and its contents were skipped.");
                    championships.RemoveAt(championshipIndex);
                }
                else
                {
                    championshipIndex++;
                }
            }

            foreach (Championship championship in championships)
            {
                if (championship == null || championship.Tournaments == null)
                    continue;

                for (int tournamentIndex = 0; tournamentIndex < championship.Tournaments.Count;)
                {
                    Tournament tournament = championship.Tournaments[tournamentIndex];
                    if (tournament != null && !tournamentIds.Add(tournament.ID))
                    {
                        ImportLog.Skipped.Add("Tournament ID " + tournament.ID + " was duplicated; the later tournament and its contents were skipped.");
                        championship.Tournaments.RemoveAt(tournamentIndex);
                    }
                    else
                    {
                        tournamentIndex++;
                    }
                }

                foreach (Tournament tournament in championship.Tournaments)
                {
                    if (tournament == null)
                        continue;
                    if (tournament.Teams != null)
                    {
                        for (int teamIndex = 0; teamIndex < tournament.Teams.Count;)
                        {
                            Team team = tournament.Teams[teamIndex];
                            if (team != null && !teamIds.Add(team.ID))
                            {
                                ImportLog.Skipped.Add("Team ID " + team.ID + " was duplicated; the later team and its players were skipped.");
                                tournament.Teams.RemoveAt(teamIndex);
                            }
                            else
                            {
                                teamIndex++;
                            }
                        }

                        foreach (Team team in tournament.Teams)
                        {
                            if (team == null || team.Players == null)
                                continue;
                            for (int playerIndex = 0; playerIndex < team.Players.Count;)
                            {
                                Player player = team.Players[playerIndex];
                                if (player != null && !playerIds.Add(player.ID))
                                {
                                    ImportLog.Skipped.Add("Player ID " + player.ID + " was duplicated; the later player was skipped.");
                                    team.Players.RemoveAt(playerIndex);
                                }
                                else
                                {
                                    playerIndex++;
                                }
                            }
                        }
                    }

                    if (tournament.Matchs == null)
                        continue;
                    for (int matchIndex = 0; matchIndex < tournament.Matchs.Count;)
                    {
                        Match match = tournament.Matchs[matchIndex];
                        if (match != null && !matchIds.Add(match.ID))
                        {
                            ImportLog.Skipped.Add("Match ID " + match.ID + " was duplicated; the later match was skipped.");
                            tournament.Matchs.RemoveAt(matchIndex);
                        }
                        else
                        {
                            matchIndex++;
                        }
                    }
                }
            }
        }

        private static bool TryGetProperty(JsonElement element, string propertyName, out JsonElement value)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        value = property.Value;
                        return true;
                    }
                }
            }
            value = default(JsonElement);
            return false;
        }

        private static List<Championship> ConvertJsonImportDocument(JsonImportDocument document)
        {
            List<Championship> championships = new List<Championship>();
            foreach (JsonImportChampionship source in document.Championships ?? new List<JsonImportChampionship>())
            {
                Championship championship = new Championship(source.ID, source.Name, source.Year, new List<Tournament>());
                foreach (JsonImportTournament sourceTournament in source.Tournaments ?? new List<JsonImportTournament>())
                {
                    Tournament tournament = new Tournament
                    {
                        ID = sourceTournament.ID,
                        Name = sourceTournament.Name,
                        Game = sourceTournament.Game,
                        Teams = new List<Team>(),
                        Matchs = new List<Match>()
                    };
                    foreach (JsonImportTeam sourceTeam in sourceTournament.Teams ?? new List<JsonImportTeam>())
                    {
                        Team team = new Team
                        {
                            ID = sourceTeam.ID,
                            Name = sourceTeam.Name,
                            Country = sourceTeam.Country,
                            Players = new List<Player>()
                        };
                        foreach (JsonImportPlayer sourcePlayer in sourceTeam.Players ?? new List<JsonImportPlayer>())
                            team.Players.Add(new Player { ID = sourcePlayer.ID, Name = sourcePlayer.Name, NickName = sourcePlayer.NickName, Age = sourcePlayer.Age, Points = sourcePlayer.Points ?? new List<int>() });
                        tournament.Teams.Add(team);
                    }
                    foreach (JsonImportMatch sourceMatch in sourceTournament.Matches ?? new List<JsonImportMatch>())
                    {
                        Team teamA = tournament.Teams.Find(team => team.ID == sourceMatch.TeamAID);
                        Team teamB = tournament.Teams.Find(team => team.ID == sourceMatch.TeamBID);
                        if (teamA == null || teamB == null)
                            throw new InvalidDataException("A JSON match references a team that is not registered in its tournament.");
                        tournament.Matchs.Add(new Match { ID = sourceMatch.ID, DateMatch = sourceMatch.Date, TeamHouse = teamA, TeamVisitor = teamB, ResultTeamHouse = sourceMatch.ResultA ?? 0, ResultTeamVisitor = sourceMatch.ResultB ?? 0 });
                    }
                    championship.Tournaments.Add(tournament);
                }
                championships.Add(championship);
            }
            return championships;
        }

        private static List<Championship> ConvertJsonChampionships(JsonChampionships document)
        {
            List<Championship> championships = new List<Championship>();
            foreach (JsonChampionship source in document.Championships ?? new List<JsonChampionship>())
            {
                Championship championship = new Championship(source.ID, source.Name, source.Year, new List<Tournament>());
                foreach (JsonTournament sourceTournament in source.Tournaments ?? new List<JsonTournament>())
                {
                    Tournament tournament = new Tournament
                    {
                        ID = sourceTournament.ID,
                        Name = sourceTournament.Name,
                        Game = sourceTournament.Game,
                        Teams = new List<Team>(),
                        Matchs = new List<Match>()
                    };
                    foreach (JsonTeam sourceTeam in sourceTournament.Teams ?? new List<JsonTeam>())
                    {
                        Team team = new Team
                        {
                            ID = sourceTeam.ID,
                            Name = sourceTeam.Name,
                            Country = sourceTeam.Country,
                            Players = new List<Player>()
                        };
                        foreach (JsonPlayer sourcePlayer in sourceTeam.Players ?? new List<JsonPlayer>())
                            team.Players.Add(new Player { ID = sourcePlayer.ID, Name = sourcePlayer.Name, NickName = sourcePlayer.Nickname, Age = sourcePlayer.Age, Points = sourcePlayer.Points ?? new List<int>() });
                        tournament.Teams.Add(team);
                    }
                    foreach (JsonMatch sourceMatch in sourceTournament.Matches ?? new List<JsonMatch>())
                    {
                        Team teamA = tournament.Teams.Find(team => team.ID == sourceMatch.TeamAId);
                        Team teamB = tournament.Teams.Find(team => team.ID == sourceMatch.TeamBId);
                        if (teamA == null || teamB == null)
                            throw new InvalidDataException("A JSON match references a team that is not registered in its tournament.");
                        tournament.Matchs.Add(new Match { ID = sourceMatch.ID, DateMatch = sourceMatch.Date, TeamHouse = teamA, TeamVisitor = teamB, ResultTeamHouse = sourceMatch.ResultA, ResultTeamVisitor = sourceMatch.ResultB });
                    }
                    championship.Tournaments.Add(tournament);
                }
                championships.Add(championship);
            }
            return championships;
        }

        public static void ExportXml(string path)
        {
            XmlChampionships document = new XmlChampionships();
            foreach (Championship championship in DataBase.Championships)
            {
                XmlChampionship xmlChampionship = new XmlChampionship
                {
                    Id = championship.ID,
                    Name = championship.Name,
                    Year = championship.Year
                };
                foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
                {
                    XmlTournament xmlTournament = new XmlTournament
                    {
                        Id = tournament.ID,
                        Name = tournament.Name,
                        Game = tournament.Game
                    };
                    foreach (Team team in tournament.Teams ?? new List<Team>())
                    {
                        XmlTeam xmlTeam = new XmlTeam
                        {
                            Id = team.ID,
                            Name = team.Name,
                            Country = team.Country
                        };
                        foreach (Player player in team.Players ?? new List<Player>())
                            xmlTeam.Players.Add(new XmlPlayer { Id = player.ID, Name = player.Name, Nickname = player.NickName, Age = player.Age, Points = player.Points ?? new List<int>() });
                        xmlTournament.Teams.Add(xmlTeam);
                    }
                    foreach (Match match in tournament.Matchs ?? new List<Match>())
                        xmlTournament.Matches.Add(new XmlMatch { Id = match.ID, Date = match.DateMatch, TeamAId = match.TeamHouse == null ? -1 : match.TeamHouse.ID, TeamBId = match.TeamVisitor == null ? -1 : match.TeamVisitor.ID, ResultA = match.ResultTeamHouse, ResultB = match.ResultTeamVisitor });
                    xmlChampionship.Tournaments.Add(xmlTournament);
                }
                document.Championships.Add(xmlChampionship);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(XmlChampionships));
            using (FileStream stream = File.Create(path))
                serializer.Serialize(stream, document);
        }

        public static void ImportXml(string path)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(XmlChampionships));
            XmlChampionships document;
            using (FileStream stream = File.OpenRead(path))
                document = serializer.Deserialize(stream) as XmlChampionships;
            if (document == null)
                throw new InvalidDataException("The XML file contains no championship data.");

            List<Championship> championships = new List<Championship>();
            foreach (XmlChampionship xmlChampionship in document.Championships)
            {
                Championship championship = new Championship(xmlChampionship.Id, xmlChampionship.Name, xmlChampionship.Year, new List<Tournament>());
                foreach (XmlTournament xmlTournament in xmlChampionship.Tournaments)
                {
                    Tournament tournament = new Tournament
                    {
                        ID = xmlTournament.Id,
                        Name = xmlTournament.Name,
                        Game = xmlTournament.Game,
                        Teams = new List<Team>(),
                        Matchs = new List<Match>()
                    };
                    foreach (XmlTeam xmlTeam in xmlTournament.Teams)
                    {
                        Team team = new Team
                        {
                            ID = xmlTeam.Id,
                            Name = xmlTeam.Name,
                            Country = xmlTeam.Country,
                            Players = new List<Player>()
                        };
                        foreach (XmlPlayer xmlPlayer in xmlTeam.Players)
                            team.Players.Add(new Player { ID = xmlPlayer.Id, Name = xmlPlayer.Name, NickName = xmlPlayer.Nickname, Age = xmlPlayer.Age, Points = xmlPlayer.Points });
                        tournament.Teams.Add(team);
                    }
                    foreach (XmlMatch xmlMatch in xmlTournament.Matches)
                    {
                        Team teamA = tournament.Teams.Find(team => team.ID == xmlMatch.TeamAId);
                        Team teamB = tournament.Teams.Find(team => team.ID == xmlMatch.TeamBId);
                        if (xmlMatch.TeamAId >= 0 && teamA == null || xmlMatch.TeamBId >= 0 && teamB == null)
                            throw new InvalidDataException("A match references a team that is not registered in its tournament.");
                        tournament.Matchs.Add(new Match { ID = xmlMatch.Id, DateMatch = xmlMatch.Date, TeamHouse = teamA, TeamVisitor = teamB, ResultTeamHouse = xmlMatch.ResultA, ResultTeamVisitor = xmlMatch.ResultB });
                    }
                    tournament.Layout = MatchLayoutPresets.ForGame(tournament.Game);
                    championship.Tournaments.Add(tournament);
                }
                championships.Add(championship);
            }

            ValidateImportedData(championships);
            DataBase.Championships.Clear();
            DataBase.Championships.AddRange(championships);
            RebuildRegistries();
        }

        private static void ValidateImportedData(List<Championship> championships)
        {
            List<string> errors = new List<string>();
            if (championships == null)
                throw new InvalidDataException("No championship data was found.");

            List<int> championshipIds = new List<int>();
            List<int> tournamentIds = new List<int>();
            List<int> teamIds = new List<int>();
            List<int> playerIds = new List<int>();
            List<int> matchIds = new List<int>();

            foreach (Championship championship in championships)
            {
                if (championship == null) { errors.Add("A championship entry is empty."); continue; }
                if (string.IsNullOrWhiteSpace(championship.Name)) errors.Add("Championship names are required.");
                if (championshipIds.Contains(championship.ID)) errors.Add("Duplicate championship ID: " + championship.ID);
                championshipIds.Add(championship.ID);
                foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
                {
                    if (tournament == null) { errors.Add("A tournament entry is empty."); continue; }
                    if (string.IsNullOrWhiteSpace(tournament.Name)) errors.Add("Tournament names are required.");
                    if (tournamentIds.Contains(tournament.ID)) errors.Add("Duplicate tournament ID: " + tournament.ID);
                    tournamentIds.Add(tournament.ID);
                    foreach (Team team in tournament.Teams ?? new List<Team>())
                    {
                        if (team == null) { errors.Add("A team entry is empty."); continue; }
                        if (string.IsNullOrWhiteSpace(team.Name)) errors.Add("Team names are required.");
                        if (teamIds.Contains(team.ID)) errors.Add("Duplicate team ID: " + team.ID);
                        teamIds.Add(team.ID);
                        foreach (Player player in team.Players ?? new List<Player>())
                        {
                            if (player == null) { errors.Add("A player entry is empty."); continue; }
                            if (string.IsNullOrWhiteSpace(player.Name) || string.IsNullOrWhiteSpace(player.NickName)) errors.Add("Player names and nicknames are required.");
                            if (player.Age < 15 || player.Age > 45) errors.Add("Player " + player.ID + " must be between 15 and 45 years old.");
                            if (playerIds.Contains(player.ID)) errors.Add("Duplicate player ID: " + player.ID);
                            playerIds.Add(player.ID);
                            foreach (int point in player.Points ?? new List<int>())
                                if (point < 0 || point > 100) errors.Add("Player " + player.ID + " has a score outside 0-100.");
                        }
                    }
                    foreach (Match match in tournament.Matchs ?? new List<Match>())
                    {
                        if (match == null) { errors.Add("A match entry is empty."); continue; }
                        if (matchIds.Contains(match.ID)) errors.Add("Duplicate match ID: " + match.ID);
                        matchIds.Add(match.ID);
                        if (match.TeamHouse == null || match.TeamVisitor == null || match.TeamHouse.ID == match.TeamVisitor.ID)
                            errors.Add("Match " + match.ID + " must have two different registered teams.");
                        else if (!(tournament.Teams ?? new List<Team>()).Exists(team => team.ID == match.TeamHouse.ID)
                            || !(tournament.Teams ?? new List<Team>()).Exists(team => team.ID == match.TeamVisitor.ID))
                            errors.Add("Match " + match.ID + " uses a team that is not registered in its tournament.");
                    }
                }
            }

            if (errors.Count > 0)
                throw new InvalidDataException("The imported data is invalid:" + Environment.NewLine + string.Join(Environment.NewLine, errors.Take(10)));
        }

        public class JsonImportDocument
        {
            public List<JsonImportChampionship> Championships { get; set; } = new List<JsonImportChampionship>();
        }

        public class JsonImportChampionship
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public int Year { get; set; }
            public List<JsonImportTournament> Tournaments { get; set; } = new List<JsonImportTournament>();
        }

        public class JsonImportTournament
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Game { get; set; }
            public List<JsonImportTeam> Teams { get; set; } = new List<JsonImportTeam>();
            public List<JsonImportMatch> Matches { get; set; } = new List<JsonImportMatch>();
        }

        public class JsonImportTeam
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Country { get; set; }
            public List<JsonImportPlayer> Players { get; set; } = new List<JsonImportPlayer>();
        }

        public class JsonImportPlayer
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string NickName { get; set; }
            public int Age { get; set; }
            public List<int> Points { get; set; } = new List<int>();
        }

        public class JsonImportMatch
        {
            public int ID { get; set; }
            public DateTime Date { get; set; }
            public int TeamAID { get; set; }
            public int TeamBID { get; set; }
            public int? ResultA { get; set; }
            public int? ResultB { get; set; }
        }

        public class JsonChampionships
        {
            [JsonPropertyName("campeonatos")]
            public List<JsonChampionship> Championships { get; set; } = new List<JsonChampionship>();
        }

        public class JsonChampionship
        {
            [JsonPropertyName("id")] public int ID { get; set; }
            [JsonPropertyName("nome")] public string Name { get; set; }
            [JsonPropertyName("ano")] public int Year { get; set; }
            [JsonPropertyName("torneios")] public List<JsonTournament> Tournaments { get; set; } = new List<JsonTournament>();
        }

        public class JsonTournament
        {
            [JsonPropertyName("id")] public int ID { get; set; }
            [JsonPropertyName("nome")] public string Name { get; set; }
            [JsonPropertyName("jogo")] public string Game { get; set; }
            [JsonPropertyName("equipas")] public List<JsonTeam> Teams { get; set; } = new List<JsonTeam>();
            [JsonPropertyName("partidas")] public List<JsonMatch> Matches { get; set; } = new List<JsonMatch>();
        }

        public class JsonTeam
        {
            [JsonPropertyName("id")] public int ID { get; set; }
            [JsonPropertyName("nome")] public string Name { get; set; }
            [JsonPropertyName("pais")] public string Country { get; set; }
            [JsonPropertyName("jogadores")] public List<JsonPlayer> Players { get; set; } = new List<JsonPlayer>();
        }

        public class JsonPlayer
        {
            [JsonPropertyName("id")] public int ID { get; set; }
            [JsonPropertyName("nome")] public string Name { get; set; }
            [JsonPropertyName("nickname")] public string Nickname { get; set; }
            [JsonPropertyName("idade")] public int Age { get; set; }
            [JsonPropertyName("pontuacoes")] public List<int> Points { get; set; } = new List<int>();
        }

        public class JsonMatch
        {
            [JsonPropertyName("id")] public int ID { get; set; }
            [JsonPropertyName("data")] public DateTime Date { get; set; }
            [JsonPropertyName("idequipaA")] public int TeamAId { get; set; }
            [JsonPropertyName("idequipaB")] public int TeamBId { get; set; }
            [JsonPropertyName("resultadoA")] public int ResultA { get; set; }
            [JsonPropertyName("resultadoB")] public int ResultB { get; set; }
        }

        [XmlRoot("Campeonatos")]
        public class XmlChampionships
        {
            [XmlElement("Campeonato")]
            public List<XmlChampionship> Championships { get; set; } = new List<XmlChampionship>();
        }

        public class XmlChampionship
        {
            public int Id { get; set; }
            [XmlElement("Nome")]
            public string Name { get; set; }
            [XmlElement("Ano")]
            public int Year { get; set; }
            [XmlArray("Torneios"), XmlArrayItem("Torneio")]
            public List<XmlTournament> Tournaments { get; set; } = new List<XmlTournament>();
        }

        public class XmlTournament
        {
            public int Id { get; set; }
            [XmlElement("Nome")]
            public string Name { get; set; }
            [XmlElement("Jogo")]
            public string Game { get; set; }
            [XmlArray("Equipas"), XmlArrayItem("Equipa")]
            public List<XmlTeam> Teams { get; set; } = new List<XmlTeam>();
            [XmlArray("Partidas"), XmlArrayItem("Partida")]
            public List<XmlMatch> Matches { get; set; } = new List<XmlMatch>();
        }

        public class XmlTeam
        {
            public int Id { get; set; }
            [XmlElement("Nome")]
            public string Name { get; set; }
            [XmlElement("Pais")]
            public string Country { get; set; }
            [XmlArray("Jogadores"), XmlArrayItem("Jogador")]
            public List<XmlPlayer> Players { get; set; } = new List<XmlPlayer>();
        }

        public class XmlPlayer
        {
            public int Id { get; set; }
            [XmlElement("Nome")]
            public string Name { get; set; }
            public string Nickname { get; set; }
            [XmlElement("Idade")]
            public int Age { get; set; }
            [XmlArray("Pontuacoes"), XmlArrayItem("Ponto")]
            public List<int> Points { get; set; } = new List<int>();
        }

        public class XmlMatch
        {
            public int Id { get; set; }
            [XmlElement("Data")]
            public DateTime Date { get; set; }
            [XmlElement("IdEquipaA")]
            public int TeamAId { get; set; }
            [XmlElement("IdEquipaB")]
            public int TeamBId { get; set; }
            [XmlElement("ResultadoA")]
            public int ResultA { get; set; }
            [XmlElement("ResultadoB")]
            public int ResultB { get; set; }
        }

        // Deserialization bypasses the constructors, so rebuild the ID registries here.
        private static void RebuildRegistries()
        {
            DataBase.TournamentsIDs.Clear();
            DataBase.TeamsIDs.Clear();
            DataBase.PlayersIDs.Clear();
            DataBase.MatchersIDs.Clear();

            foreach (Championship c in DataBase.Championships)
            {
                foreach (Tournament t in c.Tournaments)
                {
                    if (!DataBase.TournamentsIDs.Contains(t.ID))
                        DataBase.TournamentsIDs.Add(t.ID);

                    foreach (Team team in t.Teams)
                    {
                        if (!DataBase.TeamsIDs.Exists(x => x.ID == team.ID))
                            DataBase.TeamsIDs.Add(team);
                        if (team.Players == null)
                            team.Players = new List<Player>();
                        foreach (Player p in team.Players)
                            if (!DataBase.PlayersIDs.Exists(x => x.ID == p.ID))
                                DataBase.PlayersIDs.Add(p);
                    }

                    foreach (Match m in t.Matchs)
                        if (!DataBase.MatchersIDs.Contains(m.ID))
                            DataBase.MatchersIDs.Add(m.ID);
                }
            }
        }
    }
}
