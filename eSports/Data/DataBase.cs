using eSports.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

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

    // Cria conversores para listas JSON, permitindo ignorar elementos inválidos.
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

    // Lê e escreve listas JSON do tipo T, registando os elementos que não podem ser importados.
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

        // Converte os dados da aplicação para o formato intermédio e guarda-os num ficheiro JSON.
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

        // Importa a lista de jogos de um ficheiro JSON sem adicionar nomes repetidos.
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

        // Guarda a lista atual de jogos num ficheiro JSON.
        public static void ExportGames(string path)
        {
            string json = JsonSerializer.Serialize(DataBase.Games, ExportOptions);
            File.WriteAllText(path, json);
        }

        // Importa os campeonatos de JSON, trata formatos alternativos e valida os dados recebidos.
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

                        // As partidas são guardadas com cópias próprias das equipas:
                        // voltar a associá-las aos objetos das equipas do respetivo torneio.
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

        // Remove objetos com IDs repetidos e regista os elementos ignorados.
        private static void RemoveDuplicateJsonObjects(List<Championship> championships)
        {
            // Mantém a primeira ocorrência de cada ID e regista os duplicados para informar o utilizador.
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

        // Procura uma propriedade JSON sem distinguir letras maiúsculas de minúsculas.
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

        // Converte os objetos intermédios do JSON nas classes utilizadas pela aplicação.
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

        // Converte o formato JSON em português para a estrutura interna da aplicação.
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

        // Constrói manualmente a estrutura XML e grava-a no caminho indicado.
        public static void ExportXml(string path)
        {
            // Build the XML document manually using XElement objects.
            XElement root = new XElement("Campeonatos");

            foreach (Championship championship in DataBase.Championships ?? new List<Championship>())
            {
                XElement xmlChampionship = new XElement("Campeonato",
                    new XElement("Id", championship.ID.ToString(CultureInfo.InvariantCulture)),
                    new XElement("Nome", championship.Name ?? string.Empty),
                    new XElement("Ano", championship.Year.ToString(CultureInfo.InvariantCulture)));

                XElement tournamentsElement = new XElement("Torneios");

                foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
                {
                    XElement xmlTournament = new XElement("Torneio",
                        new XElement("Id", tournament.ID.ToString(CultureInfo.InvariantCulture)),
                        new XElement("Nome", tournament.Name ?? string.Empty),
                        new XElement("Jogo", tournament.Game ?? string.Empty));

                    XElement teamsElement = new XElement("Equipas");

                    foreach (Team team in tournament.Teams ?? new List<Team>())
                    {
                        XElement xmlTeam = new XElement("Equipa",
                            new XElement("Id", team.ID.ToString(CultureInfo.InvariantCulture)),
                            new XElement("Nome", team.Name ?? string.Empty),
                            new XElement("Pais", team.Country ?? string.Empty));

                        XElement playersElement = new XElement("Jogadores");

                        foreach (Player player in team.Players ?? new List<Player>())
                        {
                            XElement xmlPlayer = new XElement("Jogador",
                                new XElement("Id", player.ID.ToString(CultureInfo.InvariantCulture)),
                                new XElement("Nome", player.Name ?? string.Empty),
                                new XElement("Nickname", player.NickName ?? string.Empty),
                                new XElement("Idade", player.Age.ToString(CultureInfo.InvariantCulture)));

                            XElement pointsElement = new XElement("Pontuacoes");
                            foreach (int point in player.Points ?? new List<int>())
                                pointsElement.Add(new XElement("Ponto", point.ToString(CultureInfo.InvariantCulture)));

                            xmlPlayer.Add(pointsElement);
                            playersElement.Add(xmlPlayer);
                        }

                        xmlTeam.Add(playersElement);
                        teamsElement.Add(xmlTeam);
                    }

                    XElement matchesElement = new XElement("Partidas");

                    foreach (Match match in tournament.Matchs ?? new List<Match>())
                    {
                        matchesElement.Add(new XElement("Partida",
                            new XElement("Id", match.ID.ToString(CultureInfo.InvariantCulture)),
                            new XElement("Data", match.DateMatch.ToString("o", CultureInfo.InvariantCulture)),
                            new XElement("IdEquipaA", (match.TeamHouse == null ? -1 : match.TeamHouse.ID).ToString(CultureInfo.InvariantCulture)),
                            new XElement("IdEquipaB", (match.TeamVisitor == null ? -1 : match.TeamVisitor.ID).ToString(CultureInfo.InvariantCulture)),
                            new XElement("ResultadoA", match.ResultTeamHouse.ToString(CultureInfo.InvariantCulture)),
                            new XElement("ResultadoB", match.ResultTeamVisitor.ToString(CultureInfo.InvariantCulture))));
                    }

                    xmlTournament.Add(teamsElement, matchesElement);
                    tournamentsElement.Add(xmlTournament);
                }

                xmlChampionship.Add(tournamentsElement);
                root.Add(xmlChampionship);
            }

            XDocument document = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                root);

            document.Save(path);
        }

        // Lê o ficheiro XML manualmente, converte os dados e atualiza os registos da aplicação.
        public static void ImportXml(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("The XML file was not found.", path);

            XDocument xmlDocument = XDocument.Load(path);
            XmlChampionships translatedDocument = ConvertXmlDocument(xmlDocument);
            List<Championship> championships = ConvertXmlChampionships(translatedDocument);

            ValidateImportedData(championships);
            DataBase.Championships.Clear();
            DataBase.Championships.AddRange(championships);
            RebuildRegistries();
        }

        // Converte o documento XML em objetos intermédios.
        // Os nomes dos elementos são comparados sem distinguir maiúsculas de minúsculas.
        // Lê os elementos XML e preenche manualmente os objetos intermédios.
        private static XmlChampionships ConvertXmlDocument(XDocument document)
        {
            if (document == null || document.Root == null)
                throw new InvalidDataException("The XML file contains no championship data.");

            XmlChampionships result = new XmlChampionships();

            foreach (XElement xmlChampionship in GetChildElements(document.Root, "Campeonato"))
            {
                XmlChampionship championship = new XmlChampionship
                {
                    Id = ReadInt(xmlChampionship, "Id"),
                    Name = ReadString(xmlChampionship, "Nome"),
                    Year = ReadInt(xmlChampionship, "Ano")
                };

                XElement tournamentsElement = FindChildElement(xmlChampionship, "Torneios");
                foreach (XElement xmlTournament in GetChildElements(tournamentsElement, "Torneio"))
                {
                    XmlTournament tournament = new XmlTournament
                    {
                        Id = ReadInt(xmlTournament, "Id"),
                        Name = ReadString(xmlTournament, "Nome"),
                        Game = ReadString(xmlTournament, "Jogo")
                    };

                    XElement teamsElement = FindChildElement(xmlTournament, "Equipas");
                    foreach (XElement xmlTeam in GetChildElements(teamsElement, "Equipa"))
                    {
                        XmlTeam team = new XmlTeam
                        {
                            Id = ReadInt(xmlTeam, "Id"),
                            Name = ReadString(xmlTeam, "Nome"),
                            Country = ReadString(xmlTeam, "Pais")
                        };

                        XElement playersElement = FindChildElement(xmlTeam, "Jogadores");
                        foreach (XElement xmlPlayer in GetChildElements(playersElement, "Jogador"))
                        {
                            XmlPlayer player = new XmlPlayer
                            {
                                Id = ReadInt(xmlPlayer, "Id"),
                                Name = ReadString(xmlPlayer, "Nome"),
                                Nickname = ReadString(xmlPlayer, "Nickname"),
                                Age = ReadInt(xmlPlayer, "Idade")
                            };

                            XElement pointsElement = FindChildElement(xmlPlayer, "Pontuacoes");
                            foreach (XElement point in GetChildElements(pointsElement, "Ponto"))
                                player.Points.Add(ReadIntValue(point));

                            team.Players.Add(player);
                        }

                        tournament.Teams.Add(team);
                    }

                    XElement matchesElement = FindChildElement(xmlTournament, "Partidas");
                    foreach (XElement xmlMatch in GetChildElements(matchesElement, "Partida"))
                    {
                        tournament.Matches.Add(new XmlMatch
                        {
                            Id = ReadInt(xmlMatch, "Id"),
                            Date = ReadDate(xmlMatch, "Data"),
                            TeamAId = ReadInt(xmlMatch, "IdEquipaA"),
                            TeamBId = ReadInt(xmlMatch, "IdEquipaB"),
                            ResultA = ReadInt(xmlMatch, "ResultadoA"),
                            ResultB = ReadInt(xmlMatch, "ResultadoB")
                        });
                    }

                    championship.Tournaments.Add(tournament);
                }

                result.Championships.Add(championship);
            }

            return result;
        }

        // Converte os objetos intermédios XML nas classes de dados da aplicação.
        // Transforma os objetos intermédios XML em campeonatos, torneios, equipas, jogadores e partidas.
        private static List<Championship> ConvertXmlChampionships(XmlChampionships document)
        {
            List<Championship> championships = new List<Championship>();

            foreach (XmlChampionship source in document.Championships)
            {
                Championship championship = new Championship(
                    source.Id, source.Name, source.Year, new List<Tournament>());

                foreach (XmlTournament sourceTournament in source.Tournaments)
                {
                    Tournament tournament = new Tournament
                    {
                        ID = sourceTournament.Id,
                        Name = sourceTournament.Name,
                        Game = sourceTournament.Game,
                        Teams = new List<Team>(),
                        Matchs = new List<Match>()
                    };

                    foreach (XmlTeam sourceTeam in sourceTournament.Teams)
                    {
                        Team team = new Team
                        {
                            ID = sourceTeam.Id,
                            Name = sourceTeam.Name,
                            Country = sourceTeam.Country,
                            Players = new List<Player>()
                        };

                        foreach (XmlPlayer sourcePlayer in sourceTeam.Players)
                        {
                            team.Players.Add(new Player
                            {
                                ID = sourcePlayer.Id,
                                Name = sourcePlayer.Name,
                                NickName = sourcePlayer.Nickname,
                                Age = sourcePlayer.Age,
                                Points = sourcePlayer.Points ?? new List<int>()
                            });
                        }

                        tournament.Teams.Add(team);
                    }

                    foreach (XmlMatch sourceMatch in sourceTournament.Matches)
                    {
                        Team teamA = tournament.Teams.Find(team => team.ID == sourceMatch.TeamAId);
                        Team teamB = tournament.Teams.Find(team => team.ID == sourceMatch.TeamBId);

                        if ((sourceMatch.TeamAId >= 0 && teamA == null)
                            || (sourceMatch.TeamBId >= 0 && teamB == null))
                            throw new InvalidDataException(
                                "An XML match references a team that is not registered in its tournament.");

                        tournament.Matchs.Add(new Match
                        {
                            ID = sourceMatch.Id,
                            DateMatch = sourceMatch.Date,
                            TeamHouse = teamA,
                            TeamVisitor = teamB,
                            ResultTeamHouse = sourceMatch.ResultA,
                            ResultTeamVisitor = sourceMatch.ResultB
                        });
                    }

                    tournament.Layout = MatchLayoutPresets.ForGame(tournament.Game);
                    championship.Tournaments.Add(tournament);
                }

                championships.Add(championship);
            }

            return championships;
        }

        // Procura um elemento filho sem distinguir maiúsculas de minúsculas.
        // Encontra o primeiro elemento filho com o nome indicado, ignorando maiúsculas e minúsculas.
        private static XElement FindChildElement(XElement parent, string elementName)
        {
            if (parent == null)
                return null;

            return parent.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase));
        }

        // Obtém elementos filhos com o nome indicado, ignorando diferenças entre maiúsculas e minúsculas.
        // Devolve os elementos filhos com o nome indicado, sem distinguir maiúsculas e minúsculas.
        private static IEnumerable<XElement> GetChildElements(XElement parent, string elementName)
        {
            if (parent == null)
                return Enumerable.Empty<XElement>();

            return parent.Elements().Where(element =>
                string.Equals(element.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase));
        }

        // Obtém o texto de um elemento XML; devolve null se o elemento não existir.
        private static string ReadString(XElement parent, string elementName)
        {
            XElement element = FindChildElement(parent, elementName);
            return element == null ? null : element.Value;
        }

        // Lê um valor inteiro de um elemento XML; usa zero quando o elemento está ausente.
        private static int ReadInt(XElement parent, string elementName)
        {
            XElement element = FindChildElement(parent, elementName);
            return element == null ? 0 : ReadIntValue(element);
        }

        // Converte o conteúdo de um elemento XML para inteiro usando um formato independente da região.
        private static int ReadIntValue(XElement element)
        {
            int value;
            if (element == null || !int.TryParse(element.Value, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out value))
                return 0;

            return value;
        }

        // Lê a data da partida e gera um erro se o valor não representar uma data válida.
        private static DateTime ReadDate(XElement parent, string elementName)
        {
            string value = ReadString(parent, elementName);
            DateTime result;

            if (!DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out result))
                throw new InvalidDataException("The XML file contains an invalid match date.");

            return result;
        }

        // Verifica campos obrigatórios, IDs repetidos, idades, pontuações e referências entre equipas e partidas.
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

        public class XmlChampionships
        {
            public List<XmlChampionship> Championships { get; set; } = new List<XmlChampionship>();
        }

        public class XmlChampionship
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Year { get; set; }
            public List<XmlTournament> Tournaments { get; set; } = new List<XmlTournament>();
        }

        public class XmlTournament
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Game { get; set; }
            public List<XmlTeam> Teams { get; set; } = new List<XmlTeam>();
            public List<XmlMatch> Matches { get; set; } = new List<XmlMatch>();
        }

        public class XmlTeam
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Country { get; set; }
            public List<XmlPlayer> Players { get; set; } = new List<XmlPlayer>();
        }

        public class XmlPlayer
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Nickname { get; set; }
            public int Age { get; set; }
            public List<int> Points { get; set; } = new List<int>();
        }

        public class XmlMatch
        {
            public int Id { get; set; }
            public DateTime Date { get; set; }
            public int TeamAId { get; set; }
            public int TeamBId { get; set; }
            public int ResultA { get; set; }
            public int ResultB { get; set; }
        }

        // A importação não executa os construtores; por isso, as listas de registo de IDs são reconstruídas aqui.
        // Reconstrói as listas de IDs e referências depois da importação dos dados.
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
