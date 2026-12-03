using eSports.Classes;
using eSports.Methods;
using eSports.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace eSports
{
    public partial class Form1 : Form
    {
        public Player player1 = new Player(1000, "NAME", "NICKNAME", 30);
        private readonly FlowLayoutPanel tournamentShowcases = new FlowLayoutPanel();
        private readonly FlowLayoutPanel matchShowcases = new FlowLayoutPanel();
        private readonly TextBox txtMatchSearch = new TextBox();
        private readonly Label lblMatchSearchStatus = new Label();
        private readonly TextBox txtBracketSearch = new TextBox();
        private readonly Label lblBracketSearchStatus = new Label();
        private TournamentTeamsShowcase tournamentTeamsShowcase;
        private ComboBox cbbStatsTournament;
        private TextBox txtPlayerSearch;
        private DataGridView dgvStandings;
        private DataGridView dgvPlayerStats;
        private Label lblTopPlayers;
        private bool refreshingStatistics;

        private static string DefaultDataPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Data.json"); }
        }

        private static string GamesDataPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Games.json"); }
        }

        public Form1()
        {
            // Inicializa a interface, carrega os dados persistidos e usa dados de demonstração se necessário.
            InitializeComponent();
            InitializeShowcaseTabs();
            FormClosing += SaveDefaultData;
            UiTheme.Apply(this);

            try
            {
                DataTransfer.ImportGames(GamesDataPath);
            }
            catch (Exception ex)
            {
                Logs.LogCrash(ex);
                MessageBox.Show("Could not load saved games: " + ex.Message);
            }

            // Load saved data once; only fall back to demo data if nothing was loaded.
            try
            {
                DataTransfer.ImportJson(DefaultDataPath);
            }
            catch (Exception ex)
            {
                Logs.LogCrash(ex);
                MessageBox.Show("Could not load saved data: " + ex.Message);
            }

            if (DataBase.Championships.Count == 0)
                SeedDemoData();

            UiTheme.Apply(this);
        }

        private void InitializeShowcaseTabs()
        {
            // Configura as vistas de torneios, partidas e equipas, incluindo os respetivos filtros.
            tournamentShowcases.Dock = DockStyle.Fill;
            tournamentShowcases.AutoScroll = true;
            tournamentShowcases.FlowDirection = FlowDirection.TopDown;
            tournamentShowcases.WrapContents = false;
            tournamentShowcases.Padding = new Padding(8);
            tbpTournamets.Controls.Add(tournamentShowcases);

            Panel bracketSearchBar = new Panel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(10, 8, 10, 4) };
            Label bracketSearchLabel = new Label { AutoSize = true, Location = new Point(10, 12), Text = "Filter tournaments, teams or players:" };
            txtBracketSearch.Location = new Point(205, 8);
            txtBracketSearch.Size = new Size(320, 23);
            txtBracketSearch.TextChanged += (sender, e) => FilterBracketShowcases();
            lblBracketSearchStatus.AutoSize = true;
            lblBracketSearchStatus.Location = new Point(540, 12);
            bracketSearchBar.Controls.Add(bracketSearchLabel);
            bracketSearchBar.Controls.Add(txtBracketSearch);
            bracketSearchBar.Controls.Add(lblBracketSearchStatus);
            tbpTournamets.Controls.Add(bracketSearchBar);

            matchShowcases.Dock = DockStyle.Fill;
            matchShowcases.AutoScroll = true;
            matchShowcases.FlowDirection = FlowDirection.TopDown;
            matchShowcases.WrapContents = false;
            matchShowcases.Padding = new Padding(8);
            tbpMatches.Controls.Add(matchShowcases);

            Panel matchSearchBar = new Panel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(10, 8, 10, 4) };
            Label matchSearchLabel = new Label { AutoSize = true, Location = new Point(10, 12), Text = "Search tournaments, teams or players:" };
            txtMatchSearch.Location = new Point(205, 8);
            txtMatchSearch.Size = new Size(320, 23);
            txtMatchSearch.TextChanged += (sender, e) => FilterMatchShowcases();
            lblMatchSearchStatus.AutoSize = true;
            lblMatchSearchStatus.Location = new Point(540, 12);
            matchSearchBar.Controls.Add(matchSearchLabel);
            matchSearchBar.Controls.Add(txtMatchSearch);
            matchSearchBar.Controls.Add(lblMatchSearchStatus);
            tbpMatches.Controls.Add(matchSearchBar);

            tournamentTeamsShowcase = new TournamentTeamsShowcase();
            tournamentTeamsShowcase.Dock = DockStyle.Fill;
            tbpTeamsView.Controls.Add(tournamentTeamsShowcase);
            InitializeStatisticsTab();
            InitializeNavigationActions();
        }

        private void InitializeNavigationActions()
        {
            // Adiciona ações visíveis para editar registos e exportar resultados na navegação.
            Button editButton = new Button
            {
                Name = "btnEditRecords",
                Text = "Edit records",
                Location = new Point(224, 59),
                Size = new Size(193, 42),
                Font = new Font("Microsoft Sans Serif", 11F)
            };
            editButton.Click += (sender, e) =>
            {
                using (RecordEditorForm editor = new RecordEditorForm())
                {
                    editor.ShowDialog(this);
                }
                RefreshChampionshipViews();
            };
            groupBox1.Controls.Add(editButton);

            iconButton2.Location = new Point(3, 14);
            iconButton2.Size = new Size(100, 42);
            iconButton2.Font = new Font("Microsoft Sans Serif", 10F);
            iconButton1.Location = new Point(106, 14);
            iconButton1.Size = new Size(100, 42);
            iconButton1.Font = new Font("Microsoft Sans Serif", 10F);

            Button exportResultsButton = new Button
            {
                Name = "btnExportResults",
                Text = "Results",
                Location = new Point(209, 14),
                Size = new Size(100, 42),
                Font = new Font("Microsoft Sans Serif", 10F)
            };
            exportResultsButton.Click += ExportResults_Click;
            groupBox4.Controls.Add(exportResultsButton);
        }

        private void InitializeStatisticsTab()
        {
            // Cria o separador de estatísticas, grelhas editáveis e filtros de torneio/jogador.
            TabPage statisticsPage = new TabPage("Statistics");
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 66 };
            Label tournamentLabel = new Label { AutoSize = true, Location = new Point(10, 13), Text = "Tournament:" };
            cbbStatsTournament = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(88, 9), Size = new Size(230, 23) };
            cbbStatsTournament.SelectedIndexChanged += (sender, e) => RefreshStatistics();
            Label searchLabel = new Label { AutoSize = true, Location = new Point(340, 13), Text = "Search nickname:" };
            txtPlayerSearch = new TextBox { Location = new Point(445, 9), Size = new Size(220, 23) };
            txtPlayerSearch.TextChanged += (sender, e) => RefreshStatistics();
            lblTopPlayers = new Label { AutoSize = true, Location = new Point(10, 40), Text = "Top players:" };
            toolbar.Controls.Add(tournamentLabel);
            toolbar.Controls.Add(cbbStatsTournament);
            toolbar.Controls.Add(searchLabel);
            toolbar.Controls.Add(txtPlayerSearch);
            toolbar.Controls.Add(lblTopPlayers);

            SplitContainer grids = new SplitContainer { Size = new Size(800, 500), Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 210 };
            dgvStandings = CreateStatisticsGrid();
            dgvPlayerStats = CreateStatisticsGrid();
            dgvStandings.Columns.Add("Team", "Team");
            dgvStandings.Columns.Add("Country", "Country");
            dgvStandings.Columns.Add("Wins", "Wins");
            dgvStandings.Columns.Add("Losses", "Losses");
            dgvStandings.Columns.Add("PointsFor", "Points For");
            dgvStandings.Columns.Add("PointsAgainst", "Points Against");
            dgvStandings.Columns.Add("Average", "Average Score");
            dgvPlayerStats.Columns.Add("PlayerId", "ID");
            dgvPlayerStats.Columns.Add("Name", "Name");
            dgvPlayerStats.Columns.Add("Nickname", "Nickname");
            dgvPlayerStats.Columns.Add("Age", "Age");
            dgvPlayerStats.Columns.Add("Points", "Scores (0-100, comma separated)");
            dgvPlayerStats.Columns.Add("Total", "Total Points");
            dgvPlayerStats.Columns.Add("Average", "Average");
            dgvPlayerStats.Columns["PlayerId"].ReadOnly = true;
            dgvPlayerStats.Columns["Total"].ReadOnly = true;
            dgvPlayerStats.Columns["Average"].ReadOnly = true;
            dgvPlayerStats.CellEndEdit += PlayerStatsCellEndEdit;
            dgvStandings.CellEndEdit += TeamStatsCellEndEdit;
            foreach (DataGridViewColumn column in dgvStandings.Columns)
                column.ReadOnly = column.Name != "Team" && column.Name != "Country";
            grids.Panel1.Controls.Add(dgvStandings);
            grids.Panel2.Controls.Add(dgvPlayerStats);
            statisticsPage.Controls.Add(grids);
            statisticsPage.Controls.Add(toolbar);
            tbcPages.TabPages.Add(statisticsPage);
        }

        private static DataGridView CreateStatisticsGrid()
        {
            // Cria uma grelha comum, configurada para apresentar estatísticas sem linhas vazias.
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
        }

        private void RefreshStatistics(Championship championship = null)
        {
            // Evita atualizações reentrantes enquanto os dados das grelhas são recalculados.
            if (refreshingStatistics)
                return;
            refreshingStatistics = true;
            try
            {
                RefreshStatisticsCore(championship);
            }
            finally
            {
                refreshingStatistics = false;
            }
        }

        private void RefreshStatisticsCore(Championship championship)
        {
            // Recalcula classificações e estatísticas dos jogadores para o torneio selecionado.
            if (championship == null)
                championship = cbbChampionships.SelectedItem as Championship;
            List<Tournament> tournaments = championship == null || championship.Tournaments == null
                ? new List<Tournament>() : championship.Tournaments;
            int? selectedId = (cbbStatsTournament.SelectedItem as Tournament)?.ID;
            cbbStatsTournament.DataSource = null;
            cbbStatsTournament.DataSource = tournaments;
            cbbStatsTournament.DisplayMember = "Name";
            if (selectedId.HasValue)
                cbbStatsTournament.SelectedItem = tournaments.Find(item => item.ID == selectedId.Value);

            Tournament tournament = cbbStatsTournament.SelectedItem as Tournament;
            dgvStandings.Rows.Clear();
            dgvPlayerStats.Rows.Clear();
            lblTopPlayers.Text = "Top players: No player scores recorded";
            if (tournament == null)
                return;

            List<Match> matches = tournament.Matchs ?? new List<Match>();
            var standings = (tournament.Teams ?? new List<Team>())
                .Select(team => new
                {
                    Team = team,
                    Wins = matches.Count(match => match.TeamHouse != null && match.TeamVisitor != null
                        && (match.TeamHouse.ID == team.ID && match.ResultTeamHouse > match.ResultTeamVisitor
                            || match.TeamVisitor.ID == team.ID && match.ResultTeamVisitor > match.ResultTeamHouse)),
                    Losses = matches.Count(match => match.TeamHouse != null && match.TeamVisitor != null
                        && (match.TeamHouse.ID == team.ID && match.ResultTeamHouse < match.ResultTeamVisitor
                            || match.TeamVisitor.ID == team.ID && match.ResultTeamVisitor < match.ResultTeamHouse)),
                    For = matches.Where(match => match.TeamHouse != null && match.TeamVisitor != null)
                        .Where(match => match.TeamHouse.ID == team.ID || match.TeamVisitor.ID == team.ID)
                        .Sum(match => match.TeamHouse.ID == team.ID ? match.ResultTeamHouse : match.ResultTeamVisitor),
                    Against = matches.Where(match => match.TeamHouse != null && match.TeamVisitor != null)
                        .Where(match => match.TeamHouse.ID == team.ID || match.TeamVisitor.ID == team.ID)
                        .Sum(match => match.TeamHouse.ID == team.ID ? match.ResultTeamVisitor : match.ResultTeamHouse)
                })
                .OrderByDescending(entry => entry.Wins)
                .ThenByDescending(entry => entry.For)
                .ToList();
            foreach (var entry in standings)
            {
                int played = entry.Wins + entry.Losses;
                int teamRow = dgvStandings.Rows.Add(entry.Team.Name, entry.Team.Country, entry.Wins, entry.Losses, entry.For, entry.Against,
                    played == 0 ? 0 : (double)entry.For / played);
                dgvStandings.Rows[teamRow].Tag = entry.Team;
            }

            string search = txtPlayerSearch.Text.Trim();
            var players = (tournament.Teams ?? new List<Team>())
                .Where(team => team.Players != null)
                .SelectMany(team => team.Players)
                .Where(player => player != null && (string.IsNullOrEmpty(search)
                    || (player.NickName ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0))
                .Select(player => new
                {
                    Player = player,
                    Total = (player.Points ?? new List<int>()).Sum(),
                    Average = (player.Points ?? new List<int>()).Any() ? (player.Points ?? new List<int>()).Average() : 0
                })
                .OrderByDescending(entry => entry.Average)
                .ThenByDescending(entry => entry.Total)
                .ToList();
            foreach (var entry in players)
            {
                string scores = string.Join(",", entry.Player.Points ?? new List<int>());
                int rowIndex = dgvPlayerStats.Rows.Add(entry.Player.ID, entry.Player.Name, entry.Player.NickName,
                    entry.Player.Age, scores, entry.Total, entry.Average);
                dgvPlayerStats.Rows[rowIndex].Tag = entry.Player;
            }

            string topPlayers = string.Join(", ", players.Take(3).Select(entry => entry.Player.NickName + " (" + entry.Average.ToString("0.##") + ")"));
            lblTopPlayers.Text = "Top players: " + (string.IsNullOrEmpty(topPlayers) ? "No player scores recorded" : topPlayers);
        }

        private void PlayerStatsCellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Valida e guarda alterações de nome, idade, nickname e pontuações do jogador.
            if (e.RowIndex < 0)
                return;
            Player player = dgvPlayerStats.Rows[e.RowIndex].Tag as Player;
            if (player == null)
                return;

            string name = Convert.ToString(dgvPlayerStats.Rows[e.RowIndex].Cells["Name"].Value).Trim();
            string nickname = Convert.ToString(dgvPlayerStats.Rows[e.RowIndex].Cells["Nickname"].Value).Trim();
            int age;
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(nickname)
                || !int.TryParse(Convert.ToString(dgvPlayerStats.Rows[e.RowIndex].Cells["Age"].Value), out age)
                || age < 15 || age > 45)
            {
                MessageBox.Show("Player name and nickname are required; age must be 15-45.", "Invalid player", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ScheduleStatisticsRefresh();
                return;
            }

            string scoreText = Convert.ToString(dgvPlayerStats.Rows[e.RowIndex].Cells["Points"].Value).Trim();
            List<int> scores = new List<int>();
            if (!string.IsNullOrEmpty(scoreText))
            {
                foreach (string value in scoreText.Split(','))
                {
                    int score;
                    if (!int.TryParse(value.Trim(), out score) || score < 0 || score > 100)
                    {
                        MessageBox.Show("Player scores must be whole numbers from 0 to 100, separated by commas.", "Invalid scores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ScheduleStatisticsRefresh();
                        return;
                    }
                    scores.Add(score);
                }
            }

            player.Name = name;
            player.NickName = nickname;
            player.Age = age;
            player.Points = scores;
            ScheduleStatisticsRefresh();
        }

        private void ScheduleStatisticsRefresh()
        {
            // Agenda a atualização das grelhas na thread da interface após a edição atual.
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(new MethodInvoker(() => RefreshStatistics()));
        }

        private void TeamStatsCellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Valida e guarda alterações ao nome e país da equipa na grelha de classificação.
            if (e.RowIndex < 0)
                return;
            Team team = dgvStandings.Rows[e.RowIndex].Tag as Team;
            if (team == null)
                return;

            string name = Convert.ToString(dgvStandings.Rows[e.RowIndex].Cells["Team"].Value).Trim();
            string country = Convert.ToString(dgvStandings.Rows[e.RowIndex].Cells["Country"].Value).Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Team name is required.", "Invalid team", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ScheduleStatisticsRefresh();
                return;
            }
            team.Name = name;
            team.Country = country;
        }

        private void SaveDefaultData(object sender, FormClosingEventArgs e)
        {
            // Persiste os dados do campeonato e a lista de jogos ao fechar a aplicação.
            try
            {
                DataTransfer.ExportJson(DefaultDataPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save application data: " + ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                DataTransfer.ExportGames(GamesDataPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the games list: " + ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            // Alterna o tema global e reaplica as cores a todas as janelas abertas.
            UiTheme.IsDark = !UiTheme.IsDark;
            foreach (Form form in Application.OpenForms)
                UiTheme.Apply(form);
        }

        internal void SetThemeButtonText(string text)
        {
            // Atualiza o texto do botão para indicar a opção de tema disponível.
            btnTheme.Text = text;
        }

        private void SeedDemoData()
        {
            // Cria dados de demonstração para a primeira execução sem ficheiro de dados.
            List<Player> players1 = new List<Player>()
            {
                new Player(0, "Name1", "Nickname1", 20),
                new Player(1, "Name2", "Nickname2", 20),
                new Player(2, "Name3", "Nickname3", 20),
                new Player(3, "Name4", "Nickname4", 20)
            };

            List<Player> players2 = new List<Player>()
            {
                new Player(4, "Name5", "Nickname5", 20),
                new Player(5, "Name6", "Nickname6", 20),
                new Player(6, "Name7", "Nickname7", 20),
                new Player(7, "Name8", "Nickname8", 20)
            };
            List<Team> teams = new List<Team>(){
                new Team(0, "Team 1", "Country", players1),
                new Team(1, "Team 2", "Country", players2)
            };

            List<Match> matchs = new List<Match>() {
                new Match(0,DateTime.Now, teams[0], teams[1], 1, 10)
            };
            List<Tournament> tour = new List<Tournament>(){
                new Tournament(0, "Tournament 1", "Omega Strikers", teams, matchs)
            };


            DataBase.Championships.Add(new Championship(0, "Championship 1", 2024, tour));

            DataBase.Championships[0].Tournaments[0].Teams[0].Players.Add(new Player(99, "name", "Nick", 17));
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Atualiza todas as vistas quando o campeonato selecionado muda.
            RefreshChampionshipViews();
        }

        private void RefreshChampionshipViews()
        {
            // Reconstrói bracket, partidas, equipas e estatísticas para o campeonato atual.
            ClearShowcases(tournamentShowcases);
            ClearShowcases(matchShowcases);

            Championship championship = cbbChampionships.SelectedItem as Championship;
            tournamentTeamsShowcase.SetChampionship(championship);
            RefreshStatistics(championship);
            if (championship == null)
            {
                AddEmptyState(tournamentShowcases, "Select a championship to view its tournaments.");
                AddEmptyState(matchShowcases, "Select a championship to view its matches.");
                UiTheme.Apply(this);
                return;
            }

            foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
            {
                if (tournament == null)
                    continue;

                if (tournament.Teams != null && tournament.Teams.Count >= 4)
                {
                    Panel tournamentCard = new Panel();
                    tournamentCard.Width = 1160;
                    tournamentCard.Height = 520;
                    tournamentCard.Margin = new Padding(4, 4, 4, 12);

                    Label tournamentTitle = new Label();
                    tournamentTitle.AutoSize = true;
                    tournamentTitle.Font = new Font(Font, FontStyle.Bold);
                    tournamentTitle.Location = new Point(8, 6);
                    tournamentTitle.Text = tournament.Name ?? "Tournament";
                    tournamentCard.Controls.Add(tournamentTitle);
                    tournamentCard.Tag = BuildBracketSearchText(tournament);

                    TournamentShowcase showcase = new TournamentShowcase(tournament);
                    showcase.Location = new Point(0, 28);
                    showcase.Size = new Size(1140, Math.Max(480, showcase.AutoScrollMinSize.Height));
                    tournamentCard.Height = showcase.Bottom + 12;
                    showcase.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                    showcase.MatchesChanged += TournamentShowcase_MatchesChanged;
                    tournamentCard.Controls.Add(showcase);
                    tournamentShowcases.Controls.Add(tournamentCard);
                }

                foreach (Match match in tournament.Matchs ?? new List<Match>())
                {
                    if (match == null)
                        continue;

                    Panel matchCard = new Panel();
                    matchCard.Width = 940;
                    MatchShowcase showcase = new MatchShowcase(match);
                    showcase.Location = new Point(0, 26);
                    showcase.Size = new Size(900, showcase.Height);
                    matchCard.Height = showcase.Bottom + 8;
                    matchCard.Tag = BuildMatchSearchText(tournament, match);

                    Label matchTitle = new Label();
                    matchTitle.AutoSize = true;
                    matchTitle.Font = new Font(Font, FontStyle.Bold);
                    matchTitle.Location = new Point(4, 4);
                    matchTitle.Text = (tournament.Name ?? "Tournament") + " - " + match.DateMatch.ToString("g");
                    matchCard.Controls.Add(matchTitle);
                    matchCard.Controls.Add(showcase);
                    matchShowcases.Controls.Add(matchCard);
                }
            }

            if (tournamentShowcases.Controls.Count == 0)
                AddEmptyState(tournamentShowcases, "No tournaments in this championship have at least four teams.");
            if (matchShowcases.Controls.Count == 0)
                AddEmptyState(matchShowcases, "This championship has no matches.");

            FilterMatchShowcases();
            FilterBracketShowcases();
            UiTheme.Apply(this);
        }

        private void TournamentShowcase_MatchesChanged(object sender, EventArgs e)
        {
            // Atualiza as vistas após uma partida ser criada, alterada ou removida no bracket.
            if (!IsDisposed && IsHandleCreated)
                BeginInvoke((MethodInvoker)RefreshChampionshipViews);
        }

        private static string BuildBracketSearchText(Tournament tournament)
        {
            // Junta os nomes do torneio, equipas e jogadores para a pesquisa do bracket.
            List<string> searchableValues = new List<string> { tournament == null ? string.Empty : tournament.Name };
            foreach (Team team in tournament == null ? new List<Team>() : tournament.Teams ?? new List<Team>())
                AddTeamSearchValues(searchableValues, team);
            return string.Join(" ", searchableValues.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private void FilterBracketShowcases()
        {
            // Mostra apenas os brackets que correspondem ao texto introduzido.
            string search = txtBracketSearch.Text.Trim();
            bool hasVisibleBracket = false;
            foreach (Control card in tournamentShowcases.Controls)
            {
                string searchableText = card.Tag as string;
                bool isBracketCard = searchableText != null;
                card.Visible = !isBracketCard ? string.IsNullOrEmpty(search)
                    : searchableText.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                hasVisibleBracket |= isBracketCard && card.Visible;
            }

            lblBracketSearchStatus.Text = string.IsNullOrEmpty(search) || hasVisibleBracket ? string.Empty : "No matching brackets found.";
        }

        private static string BuildMatchSearchText(Tournament tournament, Match match)
        {
            // Prepara o texto pesquisável de uma partida, incluindo torneio, equipas e jogadores.
            List<string> searchableValues = new List<string> { tournament == null ? string.Empty : tournament.Name };
            AddTeamSearchValues(searchableValues, match == null ? null : match.TeamHouse);
            AddTeamSearchValues(searchableValues, match == null ? null : match.TeamVisitor);
            return string.Join(" ", searchableValues.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private static void AddTeamSearchValues(List<string> values, Team team)
        {
            // Acrescenta à pesquisa o nome da equipa e os nomes/nicknames dos seus jogadores.
            if (team == null)
                return;

            values.Add(team.Name);
            foreach (Player player in team.Players ?? new List<Player>())
            {
                if (player != null)
                {
                    values.Add(player.Name);
                    values.Add(player.NickName);
                }
            }
        }

        private void FilterMatchShowcases()
        {
            // Filtra os cartões de partidas e informa quando não há resultados.
            string search = txtMatchSearch.Text.Trim();
            bool hasVisibleMatch = false;
            foreach (Control card in matchShowcases.Controls)
            {
                string searchableText = card.Tag as string;
                bool isMatchCard = searchableText != null;
                card.Visible = !isMatchCard ? string.IsNullOrEmpty(search)
                    : searchableText.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                hasVisibleMatch |= isMatchCard && card.Visible;
            }

            lblMatchSearchStatus.Text = string.IsNullOrEmpty(search) || hasVisibleMatch ? string.Empty : "No matching matches found.";
        }

        private static void AddEmptyState(Control container, string message)
        {
            // Apresenta uma mensagem quando a vista não contém dados para mostrar.
            Label emptyState = new Label();
            emptyState.AutoSize = true;
            emptyState.Margin = new Padding(12);
            emptyState.Text = message;
            container.Controls.Add(emptyState);
        }

        private static void ClearShowcases(Control container)
        {
            // Remove e liberta os cartões antigos antes de reconstruir uma vista.
            while (container.Controls.Count > 0)
            {
                Control control = container.Controls[0];
                container.Controls.RemoveAt(0);
                control.Dispose();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Liga a lista de campeonatos ao seletor e apresenta os dados iniciais.
            cbbChampionships.DataSource = null;
            cbbChampionships.DataSource = DataBase.Championships;
            cbbChampionships.DisplayMember = "Name";
            cbbChampionships.ValueMember = "ID";
            RefreshChampionshipViews();
            UiTheme.Apply(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Abre um ficheiro JSON, importa os dados e atualiza o seletor de campeonatos.
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON file (*.json)|*.json";
            try
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                DataTransfer.ImportJson(dialog.FileName);

                if (ImportLog.Skipped.Count > 0)
                {
                    MessageBox.Show("Some items could not be imported (" + ImportLog.Skipped.Count + "):\r\n"
                        + string.Join("\r\n", ImportLog.Skipped.Take(10)));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error importing data: " + ex.Message);
                return;
            }
            cbbChampionships.BeginUpdate();
            cbbChampionships.DataSource = null;
            cbbChampionships.DataSource = DataBase.Championships;
            cbbChampionships.DisplayMember = "Name";
            cbbChampionships.ValueMember = "ID";
            cbbChampionships.EndUpdate();
            RefreshChampionshipViews();
        }

        private void btnChampions_Click(object sender, EventArgs e)
        {
            // Exporta os dados atuais para um ficheiro JSON escolhido pelo utilizador.
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON file (*.json)|*.json";
            dialog.FileName = "Data";
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    DataTransfer.ExportJson(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
        }

        private void btn_Champions_Click(object sender, EventArgs e)
        {
            // Abre ou traz para a frente o formulário de criação de campeonato.
            FormCreateChampionship ExitForm = Application.OpenForms.OfType<FormCreateChampionship>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreateChampionship championship = new FormCreateChampionship();
                championship.Show();
            }
        }

        private void btn_Match_Click(object sender, EventArgs e)
        {
            // Abre ou reutiliza o formulário de criação de partidas.
            FormCreateMatch ExitForm = Application.OpenForms.OfType<FormCreateMatch>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreateMatch match = new FormCreateMatch();
                match.Show();
            }

        }

        private void btn_Player_Click(object sender, EventArgs e)
        {
            // Abre ou reutiliza o formulário de criação de jogadores.
            FormCreatePlayer ExitForm = Application.OpenForms.OfType<FormCreatePlayer>().FirstOrDefault();

            if (ExitForm != null)
            {
                ExitForm.BringToFront();
                ExitForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                FormCreatePlayer player = new FormCreatePlayer();
                player.Show();
            }
        }

        private void btn_Team_Click(object sender, EventArgs e)
        {
            // Encaminha o botão para o fluxo de criação de equipas.
            CreateTeam_Click(sender, e);
        }

        private void ibtnCreateChampionship_Click(object sender, EventArgs e)
        {
            // Abre o diálogo de criação de campeonato e atualiza o seletor ao fechar.
            new FormCreateChampionship().ShowDialog();
            ReloadChampionshipSelector();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            // Abre o diálogo de criação de torneio e atualiza as vistas.
            new FormCreateTourment().ShowDialog();
            RefreshChampionshipViews();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            // Abre o diálogo modal para criar um jogador.
            new FormCreatePlayer().ShowDialog();
            RefreshChampionshipViews();
        }

        private void CreateTeam_Click(object sender, EventArgs e)
        {
            // Cria uma equipa associada ao campeonato atualmente selecionado.
            FormCreateTeam teamForm = new FormCreateTeam(cbbChampionships.SelectedItem as Championship);
            teamForm.ShowDialog();
            RefreshChampionshipViews();
        }

        private void CreateMatch_Click(object sender, EventArgs e)
        {
            // Abre o diálogo de criação de partida e refresca as vistas ao terminar.
            new FormCreateMatch().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnAssociatePlayerToTeam_Click(object sender, EventArgs e)
        {
            // Abre o diálogo para associar um jogador livre a uma equipa.
            new FormAddPlayerToTeam().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnAssociateTeamToTournament_Click(object sender, EventArgs e)
        {
            // Abre o diálogo para adicionar, substituir ou remover equipas de um torneio.
            new FormAddTeamToTournament().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnAssociateMatchToTournament_Click(object sender, EventArgs e)
        {
            // Abre o diálogo para registar uma partida num torneio.
            new FormAddMatchToTournament().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnDeleteChampionship_Click(object sender, EventArgs e)
        {
            // Abre a remoção de campeonatos e recarrega o seletor depois.
            new FormDeleteChampionship().ShowDialog();
            ReloadChampionshipSelector();
        }

        private void ibtnDeleteTournament_Click(object sender, EventArgs e)
        {
            // Abre a remoção de torneios e atualiza as vistas.
            new FormDeleteTournament().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnDeleteMatch_Click(object sender, EventArgs e)
        {
            // Abre a remoção de partidas e atualiza as vistas.
            new FormDeleteMatch().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnDeleteTeam_Click(object sender, EventArgs e)
        {
            // Abre a remoção de equipas e atualiza as vistas.
            new FormDeleteTeam().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ibtnDeletePlayer_Click(object sender, EventArgs e)
        {
            // Abre a remoção de jogadores e atualiza as vistas.
            new FormDeletePlayer().ShowDialog();
            RefreshChampionshipViews();
        }

        private void ReloadChampionshipSelector()
        {
            // Recarrega os campeonatos mantendo a seleção atual sempre que possível.
            int? selectedId = (cbbChampionships.SelectedItem as Championship)?.ID;
            cbbChampionships.DataSource = null;
            cbbChampionships.DataSource = DataBase.Championships;
            cbbChampionships.DisplayMember = "Name";
            cbbChampionships.ValueMember = "ID";

            if (selectedId.HasValue)
                cbbChampionships.SelectedItem = DataBase.Championships.Find(championship => championship.ID == selectedId.Value);
            RefreshChampionshipViews();
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            // Importa dados JSON escolhidos pelo utilizador e mostra avisos de registos ignorados.
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DataTransfer.ImportJson(dialog.FileName);
                    ReloadChampionshipSelector();
                    if (ImportLog.Skipped.Count > 0)
                        MessageBox.Show("Some invalid items were skipped:" + Environment.NewLine + string.Join(Environment.NewLine, ImportLog.Skipped.Take(10)), "Import completed with warnings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not import JSON: " + ex.Message, "Import error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ImportXml_Click(object sender, EventArgs e)
        {
            // Importa um ficheiro XML e recarrega as vistas depois de validar os dados.
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DataTransfer.ImportXml(dialog.FileName);
                    ReloadChampionshipSelector();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not import XML: " + ex.Message, "Import error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportXml_Click(object sender, EventArgs e)
        {
            // Exporta os campeonatos atuais para um ficheiro XML escolhido pelo utilizador.
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
                dialog.DefaultExt = "xml";
                dialog.FileName = "Championships.xml";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DataTransfer.ExportXml(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not export XML: " + ex.Message, "Export error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void iconButton2_Click_1(object sender, EventArgs e)
        {
            // Abre o diálogo para exportar os dados atuais em formato JSON.
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON file (*.json)|*.json";
            dialog.FileName = "Data";
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    DataTransfer.ExportJson(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
        }

        private void ExportResults_Click(object sender, EventArgs e)
        {
            // Exporta os resultados de cada partida e a classificação calculada de cada torneio para CSV.
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.DefaultExt = "csv";
                dialog.FileName = "TournamentResults.csv";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder csv = new StringBuilder();
                    csv.AppendLine("RecordType,Championship,Tournament,Game,Date,Team,Opponent,Score,OpponentScore,Position,Played,Wins,Losses,PointsFor,PointsAgainst,Winner");
                    foreach (Championship championship in DataBase.Championships ?? new List<Championship>())
                    {
                        foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
                        {
                            List<Match> matches = tournament.Matchs ?? new List<Match>();
                            foreach (Match match in matches)
                            {
                                if (match == null || match.TeamHouse == null || match.TeamVisitor == null)
                                    throw new InvalidDataException("Cannot export results for a match without both teams assigned.");
                                string winner = match.ResultTeamHouse == match.ResultTeamVisitor ? "Draw" :
                                    match.ResultTeamHouse > match.ResultTeamVisitor ? match.TeamHouse.Name : match.TeamVisitor.Name;
                                AppendCsvRow(csv, "Match", championship.Name, tournament.Name, tournament.Game,
                                    match.DateMatch.ToString("yyyy-MM-dd"), match.TeamHouse.Name,
                                    match.TeamVisitor.Name, match.ResultTeamHouse.ToString(), match.ResultTeamVisitor.ToString(),
                                    "", "", "", "", "", "", winner);
                            }

                            var standings = (tournament.Teams ?? new List<Team>())
                                .Where(team => team != null)
                                .Select(team =>
                                {
                                    int wins = matches.Count(match => match != null && match.TeamHouse != null && match.TeamVisitor != null
                                        && (match.TeamHouse.ID == team.ID && match.ResultTeamHouse > match.ResultTeamVisitor
                                            || match.TeamVisitor.ID == team.ID && match.ResultTeamVisitor > match.ResultTeamHouse));
                                    int losses = matches.Count(match => match != null && match.TeamHouse != null && match.TeamVisitor != null
                                        && (match.TeamHouse.ID == team.ID && match.ResultTeamHouse < match.ResultTeamVisitor
                                            || match.TeamVisitor.ID == team.ID && match.ResultTeamVisitor < match.ResultTeamHouse));
                                    int pointsFor = matches.Where(match => match != null && match.TeamHouse != null && match.TeamVisitor != null
                                            && (match.TeamHouse.ID == team.ID || match.TeamVisitor.ID == team.ID))
                                        .Sum(match => match.TeamHouse.ID == team.ID ? match.ResultTeamHouse : match.ResultTeamVisitor);
                                    int pointsAgainst = matches.Where(match => match != null && match.TeamHouse != null && match.TeamVisitor != null
                                            && (match.TeamHouse.ID == team.ID || match.TeamVisitor.ID == team.ID))
                                        .Sum(match => match.TeamHouse.ID == team.ID ? match.ResultTeamVisitor : match.ResultTeamHouse);
                                    return new { Team = team, Wins = wins, Losses = losses, PointsFor = pointsFor, PointsAgainst = pointsAgainst };
                                })
                                .OrderByDescending(entry => entry.Wins)
                                .ThenByDescending(entry => entry.PointsFor)
                                .ToList();

                            for (int position = 0; position < standings.Count; position++)
                            {
                                var entry = standings[position];
                                AppendCsvRow(csv, "Standing", championship.Name, tournament.Name, tournament.Game,
                                    "", entry.Team.Name, "", "", "", (position + 1).ToString(),
                                    (entry.Wins + entry.Losses).ToString(), entry.Wins.ToString(), entry.Losses.ToString(),
                                    entry.PointsFor.ToString(), entry.PointsAgainst.ToString(), "");
                            }
                        }
                    }
                    File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Tournament results exported successfully.", "Export results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not export tournament results: " + ex.Message, "Export error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void AppendCsvRow(StringBuilder csv, params string[] values)
        {
            // Escapa aspas e separadores para manter as colunas do ficheiro CSV corretas.
            csv.AppendLine(string.Join(",", values.Select(value => "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"")));
        }

        private void dtpLogs_ValueChanged(object sender, EventArgs e)
        {
            // Carrega o ficheiro de registo de falhas correspondente à data escolhida.
            string logPath = Logs.GetLogFilePath(dtpLogs.Value);
            try
            {
                if (File.Exists(logPath))
                {
                    txtLogs.Text = File.ReadAllText(logPath);
                    return;
                }

                txtLogs.Clear();
                MessageBox.Show("Log não encontrado para o dia selecionado.", "Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                txtLogs.Clear();
                MessageBox.Show("Could not read the selected log file: " + ex.Message, "Log read error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                txtLogs.Clear();
                MessageBox.Show("Access to the selected log file was denied: " + ex.Message, "Log read error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private sealed class MatchEditorRow
        {
            public Tournament Tournament { get; set; }
            public Match Match { get; set; }
        }

        private sealed class RecordEditorForm : Form
        {
            private readonly TabControl tabs = new TabControl();
            private readonly Dictionary<string, DataGridView> grids = new Dictionary<string, DataGridView>();

            public RecordEditorForm()
            {
                // Cria separadores para editar os dados de campeonatos, torneios, equipas, jogadores e partidas.
                Text = "Edit records";
                StartPosition = FormStartPosition.CenterParent;
                MinimumSize = new Size(760, 420);
                Size = new Size(950, 560);
                tabs.Dock = DockStyle.Fill;
                Controls.Add(tabs);
                AddGridTab("Championships", "Championships", "ID", "Name", "Year");
                AddGridTab("Tournaments", "Tournaments", "ID", "Name", "Game");
                AddGridTab("Teams", "Teams", "ID", "Name", "Country");
                AddGridTab("Players", "Players", "ID", "Name", "Nickname", "Age", "Scores (comma separated)");
                AddGridTab("Matches", "Matches", "ID", "Tournament", "Date", "Team A", "Score A", "Team B", "Score B");
                PopulateAllGrids();
                UiTheme.Apply(this);
            }

            private void AddGridTab(string title, string key, params string[] columns)
            {
                // Cria uma grelha editável para a categoria de dados indicada.
                TabPage page = new TabPage(title);
                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    Tag = key
                };
                foreach (string column in columns)
                    grid.Columns.Add(column, column);
                grid.Columns[0].ReadOnly = true;
                grid.CellEndEdit += Grid_CellEndEdit;
                page.Controls.Add(grid);
                tabs.TabPages.Add(page);
                grids.Add(key, grid);
            }

            private void PopulateAllGrids()
            {
                // Recarrega as linhas das grelhas a partir dos objetos atualmente guardados.
                foreach (DataGridView grid in grids.Values)
                    grid.Rows.Clear();
                HashSet<int> teamIds = new HashSet<int>();
                HashSet<int> playerIds = new HashSet<int>();
                foreach (Championship championship in DataBase.Championships ?? new List<Championship>())
                {
                    AddRow("Championships", championship, championship.ID, championship.Name, championship.Year);
                    foreach (Tournament tournament in championship.Tournaments ?? new List<Tournament>())
                    {
                        AddRow("Tournaments", tournament, tournament.ID, tournament.Name, tournament.Game);
                        foreach (Team team in tournament.Teams ?? new List<Team>())
                        {
                            if (team != null && teamIds.Add(team.ID))
                                AddRow("Teams", team, team.ID, team.Name, team.Country);
                            foreach (Player player in team == null ? new List<Player>() : team.Players ?? new List<Player>())
                            {
                                if (player != null && playerIds.Add(player.ID))
                                    AddRow("Players", player, player.ID, player.Name, player.NickName, player.Age,
                                        string.Join(",", player.Points ?? new List<int>()));
                            }
                        }
                        foreach (Match match in tournament.Matchs ?? new List<Match>())
                        {
                            if (match != null)
                                AddRow("Matches", new MatchEditorRow { Tournament = tournament, Match = match }, match.ID,
                                    tournament.Name, match.DateMatch.ToString("yyyy-MM-dd"),
                                    match.TeamHouse == null ? "" : match.TeamHouse.Name, match.ResultTeamHouse,
                                    match.TeamVisitor == null ? "" : match.TeamVisitor.Name, match.ResultTeamVisitor);
                        }
                    }
                }
            }

            private void AddRow(string key, object target, params object[] values)
            {
                // Insere uma linha e guarda o objeto associado para atualizar diretamente os dados.
                DataGridView grid = grids[key];
                int rowIndex = grid.Rows.Add(values);
                grid.Rows[rowIndex].Tag = target;
                if (key == "Matches")
                {
                    grid.Rows[rowIndex].Cells[1].ReadOnly = true;
                    grid.Rows[rowIndex].Cells[3].ReadOnly = true;
                    grid.Rows[rowIndex].Cells[5].ReadOnly = true;
                }
            }

            private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
            {
                // Valida o valor editado e guarda-o no respetivo objeto do modelo.
                if (e.RowIndex < 0)
                    return;
                DataGridView grid = sender as DataGridView;
                object target = grid.Rows[e.RowIndex].Tag;
                string key = Convert.ToString(grid.Tag);
                string value = Convert.ToString(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value).Trim();
                try
                {
                    if (key == "Championships")
                    {
                        Championship item = target as Championship;
                        if (e.ColumnIndex == 1)
                        {
                            if (string.IsNullOrWhiteSpace(value)) throw new FormatException("Championship name is required.");
                            item.Name = value;
                        }
                        else if (e.ColumnIndex == 2)
                        {
                            int year;
                            if (!int.TryParse(value, out year) || year < 1) throw new FormatException("Enter a valid championship year.");
                            item.Year = year;
                        }
                    }
                    else if (key == "Tournaments")
                    {
                        Tournament item = target as Tournament;
                        if (string.IsNullOrWhiteSpace(value)) throw new FormatException("Tournament name and game are required.");
                        if (e.ColumnIndex == 1) item.Name = value;
                        else if (e.ColumnIndex == 2) item.Game = value;
                    }
                    else if (key == "Teams")
                    {
                        Team item = target as Team;
                        if (e.ColumnIndex == 1)
                        {
                            if (string.IsNullOrWhiteSpace(value)) throw new FormatException("Team name is required.");
                            item.Name = value;
                        }
                        else if (e.ColumnIndex == 2) item.Country = value;
                    }
                    else if (key == "Players")
                    {
                        Player item = target as Player;
                        if (e.ColumnIndex == 1 || e.ColumnIndex == 2)
                        {
                            if (string.IsNullOrWhiteSpace(value)) throw new FormatException("Player name and nickname are required.");
                            if (e.ColumnIndex == 1) item.Name = value;
                            else item.NickName = value;
                        }
                        else if (e.ColumnIndex == 3)
                        {
                            int age;
                            if (!int.TryParse(value, out age) || age < 15 || age > 45) throw new FormatException("Player age must be between 15 and 45.");
                            item.Age = age;
                        }
                        else if (e.ColumnIndex == 4)
                        {
                            List<int> scores = new List<int>();
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                foreach (string scoreText in value.Split(','))
                                {
                                    int score;
                                    if (!int.TryParse(scoreText.Trim(), out score) || score < 0 || score > 100)
                                        throw new FormatException("Scores must be whole numbers from 0 to 100, separated by commas.");
                                    scores.Add(score);
                                }
                            }
                            item.Points = scores;
                        }
                    }
                    else if (key == "Matches")
                    {
                        MatchEditorRow row = target as MatchEditorRow;
                        if (e.ColumnIndex == 2)
                        {
                            DateTime date;
                            if (!DateTime.TryParse(value, out date)) throw new FormatException("Enter a valid match date.");
                            row.Match.DateMatch = date;
                        }
                        else if (e.ColumnIndex == 4 || e.ColumnIndex == 6)
                        {
                            int score;
                            if (!int.TryParse(value, out score) || score < 0) throw new FormatException("Match scores must be zero or greater.");
                            if (e.ColumnIndex == 4) row.Match.ResultTeamHouse = score;
                            else row.Match.ResultTeamVisitor = score;
                        }
                    }
                }
                catch (FormatException ex)
                {
                    MessageBox.Show(this, ex.Message, "Invalid value", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    PopulateAllGrids();
                }
            }
        }
    }


    internal static class UiTheme
    {
        internal static bool IsDark { get; set; }

        private static readonly Color LightBackground = Color.FromArgb(244, 247, 251);
        private static readonly Color LightSurface = Color.White;
        private static readonly Color LightText = Color.FromArgb(31, 41, 55);
        private static readonly Color DarkBackground = Color.FromArgb(17, 24, 39);
        private static readonly Color DarkSurface = Color.FromArgb(31, 41, 55);
        private static readonly Color DarkText = Color.FromArgb(243, 244, 246);
        private static readonly Color Accent = Color.FromArgb(37, 99, 235);
        private static readonly Color Danger = Color.FromArgb(185, 55, 55);

        internal static void Apply(Form form)
        {
            // Aplica o tema atual à janela e percorre os seus controlos.
            form.BackColor = IsDark ? DarkBackground : LightBackground;
            form.ForeColor = IsDark ? DarkText : LightText;
            ApplyToChildren(form);

            Form1 mainForm = form as Form1;
            if (mainForm != null)
                mainForm.SetThemeButtonText(IsDark ? "Switch to light mode" : "Switch to dark mode");
        }

        private static bool IsInsideShowcase(Control control)
        {
            // Deteta se o controlo pertence a uma vista com cores próprias que devem ser preservadas.
            while (control != null)
            {
                if (control is MatchShowcase || control is UserControls.TournamentShowcase)
                    return true;
                control = control.Parent;
            }
            return false;
        }

        private static void ApplyToChildren(Control parent)
        {
            // Aplica recursivamente cores e estilos aos controlos subordinados.
            foreach (Control control in parent.Controls)
            {
                Color surface = IsDark ? DarkSurface : LightSurface;
                Color text = IsDark ? DarkText : LightText;
                bool preserveShowcaseColors = IsInsideShowcase(control);

                SplitterPanel tournamentMatchPanel = control as SplitterPanel;
                bool preserveTournamentMatchColor = tournamentMatchPanel != null
                    && tournamentMatchPanel.Parent != null
                    && tournamentMatchPanel.Parent.Parent is UserControls.TournamentMatch;

                if (!preserveShowcaseColors)
                {
                    if (!preserveTournamentMatchColor
                        && (control is TabPage || control is Panel || control is GroupBox || control is UserControl || control is TabControl))
                        control.BackColor = surface;
                    if (control is Label || control is GroupBox || control is CheckBox || control is RadioButton || control is LinkLabel)
                        control.ForeColor = text;
                    if (control is TextBoxBase || control is ComboBox || control is NumericUpDown || control is DateTimePicker || control is MaskedTextBox || control is ListBox || control is ListView)
                    {
                        control.BackColor = IsDark ? Color.FromArgb(55, 65, 81) : Color.White;
                        control.ForeColor = text;
                    }
                }

                ButtonBase button = preserveShowcaseColors ? null : control as ButtonBase;
                if (button != null)
                {
                    string name = (button.Name + " " + button.Text).ToLowerInvariant();
                    bool destructive = name.Contains("delete") || name.Contains("remove");
                    bool secondary = name.Contains("cancel");
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.BackColor = destructive ? Danger : secondary ? surface : Accent;
                    button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor);
                    button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor);
                    button.UseVisualStyleBackColor = false;
                    button.ForeColor = destructive || !secondary ? Color.White : text;
                    button.Cursor = Cursors.Hand;

                    FontAwesome.Sharp.IconButton iconButton = button as FontAwesome.Sharp.IconButton;
                    if (iconButton != null)
                        iconButton.IconColor = button.ForeColor;
                }

                ApplyToChildren(control);
            }
        }
    }

}