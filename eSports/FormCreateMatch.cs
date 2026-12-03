using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Xml;

namespace eSports
{
    public partial class FormCreateMatch : Form
    {
        private ComboBox cbbTournament;

        public FormCreateMatch()
        {
            // Cria os seletores de torneio/equipas e liga-os à validação do formulário.
            InitializeComponent();
            Label tournamentLabel = new Label { AutoSize = true, Location = new System.Drawing.Point(12, 61), Text = "Tournament:" };
            cbbTournament = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new System.Drawing.Point(100, 58), Size = new System.Drawing.Size(211, 24) };
            Controls.Add(tournamentLabel);
            Controls.Add(cbbTournament);
            cbbTournament.SelectedIndexChanged += TournamentSelected;
            cbbTeamA.SelectedIndexChanged += TeamSelected;
            cbbTeamB.SelectedIndexChanged += TeamSelected;
            btnCreate.Click += CreateMatch;
            UiTheme.Apply(this);
        }

        private void FormCreateMatch_Load(object sender, EventArgs e)
        {
            // Carrega todos os torneios existentes para iniciar a criação de uma partida.
            List<Tournament> tournaments = DataBase.Championships.SelectMany(championship => championship.Tournaments ?? new List<Tournament>()).ToList();
            cbbTournament.DataSource = tournaments;
            cbbTournament.DisplayMember = "Name";
            cbbTournament.SelectedIndex = -1;
            UpdateCreateButton();
        }

        private void TournamentSelected(object sender, EventArgs e)
        {
            // Atualiza as duas listas de equipas com as participantes do torneio escolhido.
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            List<Team> teams = tournament == null ? new List<Team>() : new List<Team>(tournament.Teams);
            cbbTeamA.DataSource = null;
            cbbTeamB.DataSource = null;
            cbbTeamA.DataSource = new List<Team>(teams);
            cbbTeamB.DataSource = new List<Team>(teams);
            cbbTeamA.DisplayMember = "Name";
            cbbTeamB.DisplayMember = "Name";
            cbbTeamA.SelectedIndex = -1;
            cbbTeamB.SelectedIndex = -1;
            UpdateCreateButton();
        }

        private void TeamSelected(object sender, EventArgs e)
        {
            // Revalida o botão quando uma das equipas selecionadas muda.
            UpdateCreateButton();
        }

        private void UpdateCreateButton()
        {
            // Exige duas equipas distintas do torneio antes de permitir criar a partida.
            btnCreate.Enabled = cbbTournament.SelectedItem != null
                && cbbTeamA.SelectedItem != null
                && cbbTeamB.SelectedItem != null
                && !ReferenceEquals(cbbTeamA.SelectedItem, cbbTeamB.SelectedItem);
        }

        private void CreateMatch(object sender, EventArgs e)
        {
            // Valida os campos e regista a partida no torneio selecionado.
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            Team teamA = cbbTeamA.SelectedItem as Team;
            Team teamB = cbbTeamB.SelectedItem as Team;
            int id;
            DateTime date;
            if (tournament == null || teamA == null || teamB == null || ReferenceEquals(teamA, teamB))
                return;
            if (!int.TryParse(txtID.Text.Trim(), out id) || DataBase.MatchersIDs.Contains(id))
            {
                MessageBox.Show("Enter a valid match ID that is not already in use.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!DateTime.TryParse(mtxtDate.Text, out date))
            {
                MessageBox.Show("Enter a valid match date.", "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tournament.Matchs.Add(new Match(id, date, teamA, teamB, (int)nudPointsA.Value, (int)nudPointsB.Value));
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o formulário sem guardar a partida.
            this.Close();
        }
    }
}
