using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports
{
    public partial class FormAddTeamToTournament : Form
    {
        private ComboBox[] selections;
        private Button addButton;
        private ComboBox assignedTeams;
        private Button replaceButton;
        private Button removeButton;

        public FormAddTeamToTournament()
        {
            // Prepara os seletores hierárquicos e os comandos de associação de equipas.
            InitializeComponent();
            UiTheme.Apply(this);
            selections = new[] { cbbChampionship, cbbTournament, cbbTeam };
            addButton = btnAdd;
            selections[0].SelectedIndexChanged += ChampionshipSelected;
            selections[1].SelectedIndexChanged += TournamentSelected;
            selections[2].SelectedIndexChanged += SelectionChanged;
            addButton.Click += AddTeam;

            lblTeam.Text = "Available team:";
            assignedTeams = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(140, 130), Size = new Size(255, 21), Enabled = false };
            Label assignedLabel = new Label { AutoSize = true, Location = new Point(12, 134), Text = "Registered team:" };
            replaceButton = new Button { Location = new Point(140, 165), Size = new Size(115, 25), Text = "Replace team", Enabled = false };
            removeButton = new Button { Location = new Point(260, 165), Size = new Size(100, 25), Text = "Remove team", Enabled = false };
            Controls.Add(assignedLabel);
            Controls.Add(assignedTeams);
            Controls.Add(replaceButton);
            Controls.Add(removeButton);
            ClientSize = new Size(ClientSize.Width, 210);
            btnAdd.Location = new Point(239, 177);
            btnCancel.Location = new Point(320, 177);
            assignedTeams.SelectedIndexChanged += SelectionChanged;
            replaceButton.Click += ReplaceTeam;
            removeButton.Click += RemoveTeam;
            ClientSize = new Size(ClientSize.Width, 238);
            btnAdd.Location = new Point(239, 202);
            btnCancel.Location = new Point(320, 202);

            LoadChampionships();
            UpdateControls();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem alterar a composição do torneio.
            Close();
        }

        private void LoadChampionships()
        {
            // Preenche o primeiro seletor com os campeonatos disponíveis.
            selections[0].DataSource = DataBase.Championships;
            selections[0].DisplayMember = "Name";
            selections[0].SelectedIndex = -1;
        }

        private void ChampionshipSelected(object sender, EventArgs e)
        {
            // Atualiza a lista de torneios de acordo com o campeonato escolhido.
            selections[1].DataSource = null;
            Championship championship = selections[0].SelectedItem as Championship;
            if (championship != null)
            {
                selections[1].DataSource = championship.Tournaments;
                selections[1].DisplayMember = "Name";
            }
            selections[1].SelectedIndex = -1;
            UpdateControls();
        }

        private void TournamentSelected(object sender, EventArgs e)
        {
            // Recarrega as equipas disponíveis e já inscritas no torneio selecionado.
            LoadAvailableTeams();
            UpdateControls();
        }

        private void SelectionChanged(object sender, EventArgs e)
        {
            // Atualiza a disponibilidade dos comandos quando muda uma seleção.
            UpdateControls();
        }

        private void LoadAvailableTeams()
        {
            // Exclui do seletor de adição as equipas já associadas ao torneio.
            selections[2].DataSource = null;
            assignedTeams.DataSource = null;
            Tournament tournament = selections[1].SelectedItem as Tournament;
            if (tournament != null)
            {
                List<Team> availableTeams = DataBase.TeamsIDs
                    .FindAll(team => !tournament.Teams.Exists(existing => existing.ID == team.ID));
                selections[2].DataSource = availableTeams;
                selections[2].DisplayMember = "Name";
                assignedTeams.DataSource = new List<Team>(tournament.Teams);
                assignedTeams.DisplayMember = "Name";
            }
            selections[2].SelectedIndex = -1;
            assignedTeams.SelectedIndex = -1;
        }

        private void UpdateControls()
        {
            // Ativa os botões conforme as equipas disponíveis e as já inscritas.
            Tournament tournament = selections[1].SelectedItem as Tournament;
            selections[1].Enabled = selections[0].SelectedItem != null;
            selections[2].Enabled = tournament != null;
            assignedTeams.Enabled = tournament != null;
            addButton.Enabled = selections[2].SelectedItem != null;
            replaceButton.Enabled = assignedTeams.SelectedItem != null && selections[2].SelectedItem != null;
            removeButton.Enabled = assignedTeams.SelectedItem != null;
        }

        private void AddTeam(object sender, EventArgs e)
        {
            // Associa ao torneio a equipa disponível selecionada.
            Tournament tournament = selections[1].SelectedItem as Tournament;
            Team team = selections[2].SelectedItem as Team;
            if (tournament == null || team == null)
                return;

            if (!tournament.Teams.Exists(existing => existing.ID == team.ID))
            {
                tournament.Teams.Add(team);
                LoadAvailableTeams();
                UpdateControls();
            }
        }

        private void ReplaceTeam(object sender, EventArgs e)
        {
            // Substitui uma equipa inscrita, desde que não tenha partidas associadas.
            Tournament tournament = selections[1].SelectedItem as Tournament;
            Team oldTeam = assignedTeams.SelectedItem as Team;
            Team replacement = selections[2].SelectedItem as Team;
            if (tournament == null || oldTeam == null || replacement == null)
                return;

            if (TeamHasMatches(tournament, oldTeam))
            {
                MessageBox.Show("Remove or edit this team's matches before replacing it.", "Team in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = tournament.Teams.IndexOf(oldTeam);
            tournament.Teams[index] = replacement;
            LoadAvailableTeams();
            UpdateControls();
        }

        private void RemoveTeam(object sender, EventArgs e)
        {
            // Retira do torneio a equipa selecionada, se não estiver em partidas.
            Tournament tournament = selections[1].SelectedItem as Tournament;
            Team team = assignedTeams.SelectedItem as Team;
            if (tournament == null || team == null)
                return;

            if (TeamHasMatches(tournament, team))
            {
                MessageBox.Show("Remove or edit this team's matches before removing it from the tournament.", "Team in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tournament.Teams.Remove(team);
            LoadAvailableTeams();
            UpdateControls();
        }

        private static bool TeamHasMatches(Tournament tournament, Team team)
        {
            // Indica se a equipa participa em alguma partida que impeça a sua remoção.
            return (tournament.Matchs ?? new List<Match>()).Exists(match =>
                match != null && (match.TeamHouse != null && match.TeamHouse.ID == team.ID
                    || match.TeamVisitor != null && match.TeamVisitor.ID == team.ID));
        }
    }
}
