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
    public partial class FormDeleteTeam : Form
    {
        private ComboBox[] selections;
        private Button deleteButton;

        public FormDeleteTeam()
        {
            // Carrega os campeonatos e configura os seletores de torneio e equipa.
            InitializeComponent();
            UiTheme.Apply(this);
            selections = new[] { cbbChampionship, cbbTournament, cbbTeam };
            deleteButton = btnDelete;
            selections[0].DataSource = DataBase.Championships;
            selections[0].DisplayMember = "Name";
            selections[0].SelectedIndex = -1;
            selections[0].SelectedIndexChanged += ChampionshipSelected;
            selections[1].SelectedIndexChanged += TournamentSelected;
            selections[2].SelectedIndexChanged += (sender, e) => deleteButton.Enabled = selections[2].SelectedItem != null;
            deleteButton.Text = "Delete";
            deleteButton.Click += DeleteTeam;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem remover a equipa.
            Close();
        }

        private void ChampionshipSelected(object sender, EventArgs e)
        {
            // Atualiza a lista de torneios e limpa a equipa anteriormente selecionada.
            selections[1].DataSource = null;
            Championship championship = selections[0].SelectedItem as Championship;
            if (championship != null)
            {
                selections[1].DataSource = championship.Tournaments;
                selections[1].DisplayMember = "Name";
            }
            selections[1].SelectedIndex = -1;
            selections[1].Enabled = championship != null;
            selections[2].DataSource = null;
            selections[2].Enabled = false;
            deleteButton.Enabled = false;
        }

        private void TournamentSelected(object sender, EventArgs e)
        {
            // Lista as equipas pertencentes ao torneio escolhido.
            selections[2].DataSource = null;
            Tournament tournament = selections[1].SelectedItem as Tournament;
            if (tournament != null)
            {
                selections[2].DataSource = tournament.Teams;
                selections[2].DisplayMember = "Name";
            }
            selections[2].SelectedIndex = -1;
            selections[2].Enabled = tournament != null;
            deleteButton.Enabled = false;
        }

        private void DeleteTeam(object sender, EventArgs e)
        {
            // Impede remover equipas com partidas e atualiza os IDs após a remoção.
            Tournament tournament = selections[1].SelectedItem as Tournament;
            Team team = selections[2].SelectedItem as Team;
            if (tournament == null || team == null)
                return;

            bool hasRecordedMatches = (tournament.Matchs ?? new List<Match>()).Exists(match =>
                match.TeamHouse != null && match.TeamHouse.ID == team.ID
                || match.TeamVisitor != null && match.TeamVisitor.ID == team.ID);
            if (hasRecordedMatches)
            {
                MessageBox.Show("This team cannot be deleted because it has recorded matches.", "Team in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tournament.Teams.Remove(team);
            if (!DataBase.Championships.Exists(c => c.Tournaments.Exists(t => t.Teams.Exists(existing => existing.ID == team.ID))))
                DataBase.TeamsIDs.RemoveAll(existing => existing.ID == team.ID);
            Close();
        }
    }
}
