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
    public partial class FormDeleteTournament : Form
    {
        private ComboBox[] selections;
        private Button deleteButton;

        public FormDeleteTournament()
        {
            // Carrega os campeonatos e prepara a seleção de torneios para remoção.
            InitializeComponent();
            UiTheme.Apply(this);
            selections = new[] { cbbChampionship, cbbTournament };
            deleteButton = btnDelete;
            selections[0].DataSource = DataBase.Championships;
            selections[0].DisplayMember = "Name";
            selections[0].SelectedIndex = -1;
            selections[0].SelectedIndexChanged += ChampionshipSelected;
            selections[1].SelectedIndexChanged += (sender, e) => deleteButton.Enabled = selections[1].SelectedItem != null;
            deleteButton.Text = "Delete";
            deleteButton.Click += DeleteTournament;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem remover o torneio.
            Close();
        }

        private void ChampionshipSelected(object sender, EventArgs e)
        {
            // Mostra apenas os torneios pertencentes ao campeonato escolhido.
            selections[1].DataSource = null;
            Championship championship = selections[0].SelectedItem as Championship;
            if (championship != null)
            {
                selections[1].DataSource = championship.Tournaments;
                selections[1].DisplayMember = "Name";
            }
            selections[1].SelectedIndex = -1;
            selections[1].Enabled = championship != null;
            deleteButton.Enabled = false;
        }

        private void DeleteTournament(object sender, EventArgs e)
        {
            // Remove o torneio e limpa os IDs dos seus dados que já não estejam referenciados.
            Championship championship = selections[0].SelectedItem as Championship;
            Tournament tournament = selections[1].SelectedItem as Tournament;
            if (championship == null || tournament == null)
                return;

            championship.Tournaments.Remove(tournament);
            if (!DataBase.Championships.Exists(c => c.Tournaments.Exists(existing => existing.ID == tournament.ID)))
                DataBase.TournamentsIDs.Remove(tournament.ID);
            foreach (Team team in tournament.Teams)
            {
                if (!DataBase.Championships.Exists(c => c.Tournaments.Exists(t => t.Teams.Exists(existing => existing.ID == team.ID))))
                    DataBase.TeamsIDs.RemoveAll(existing => existing.ID == team.ID);
            }
            foreach (Match match in tournament.Matchs)
            {
                if (!DataBase.Championships.Exists(c => c.Tournaments.Exists(t => t.Matchs.Exists(existing => existing.ID == match.ID))))
                    DataBase.MatchersIDs.Remove(match.ID);
            }
            Close();
        }
    }
}
