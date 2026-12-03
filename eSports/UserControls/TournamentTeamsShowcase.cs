using System;
using System.Drawing;
using System.Windows.Forms;

namespace eSports.UserControls
{
    public partial class TournamentTeamsShowcase : UserControl
    {
        public TournamentTeamsShowcase()
        {
            // Inicializa a vista e liga a seleção de torneio à apresentação das equipas.
            InitializeComponent();
            cbbTournament.SelectedIndexChanged += TournamentSelected;
        }

        public void SetChampionship(Championship championship)
        {
            // Carrega os torneios do campeonato e apresenta um estado vazio se não houver dados.
            cbbTournament.DataSource = null;
            flpTeams.Controls.Clear();

            if (championship == null || championship.Tournaments == null || championship.Tournaments.Count == 0)
            {
                cbbTournament.Enabled = false;
                ShowMessage("No tournaments in this championship.");
                return;
            }

            cbbTournament.Enabled = true;
            cbbTournament.DataSource = championship.Tournaments;
            cbbTournament.DisplayMember = "Name";
            cbbTournament.SelectedIndex = 0;
        }

        private void TournamentSelected(object sender, EventArgs e)
        {
            // Reconstrói os cartões com as equipas e jogadores do torneio escolhido.
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            flpTeams.Controls.Clear();

            if (tournament == null || tournament.Teams == null || tournament.Teams.Count == 0)
            {
                ShowMessage("No teams in this tournament.");
                return;
            }

            foreach (Team team in tournament.Teams)
            {
                GroupBox teamCard = new GroupBox();
                teamCard.Text = team.Name ?? "Unnamed team";
                teamCard.Width = Math.Max(250, flpTeams.ClientSize.Width - 30);
                teamCard.Height = 90;
                teamCard.Margin = new Padding(5);

                Label details = new Label();
                details.AutoSize = false;
                details.Dock = DockStyle.Fill;
                details.Padding = new Padding(8, 4, 8, 4);
                string country = string.IsNullOrWhiteSpace(team.Country) ? "" : "Country: " + team.Country + Environment.NewLine;
                string players = team.Players == null || team.Players.Count == 0
                    ? "No players assigned"
                    : string.Join(", ", team.Players.ConvertAll(player => player == null ? "" : player.NickName));
                details.Text = country + "Players: " + players;
                teamCard.Controls.Add(details);
                flpTeams.Controls.Add(teamCard);
            }
        }

        private void ShowMessage(string message)
        {
            // Apresenta uma mensagem informativa quando não há equipas para listar.
            Label emptyState = new Label();
            emptyState.AutoSize = true;
            emptyState.Margin = new Padding(8);
            emptyState.Text = message;
            flpTeams.Controls.Add(emptyState);
        }
    }
}
