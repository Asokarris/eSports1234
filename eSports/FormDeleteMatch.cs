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
    public partial class FormDeleteMatch : Form
    {
        private ComboBox[] selections;
        private Button deleteButton;

        public FormDeleteMatch()
        {
            // Carrega os campeonatos e liga os seletores hierárquicos de partidas.
            InitializeComponent();
            UiTheme.Apply(this);
            selections = new[] { cbbChampionship, cbbTournament, cbbMatch };
            deleteButton = btnDelete;
            selections[0].DataSource = DataBase.Championships;
            selections[0].DisplayMember = "Name";
            selections[0].SelectedIndex = -1;
            selections[0].SelectedIndexChanged += ChampionshipSelected;
            selections[1].SelectedIndexChanged += TournamentSelected;
            selections[2].SelectedIndexChanged += (sender, e) => deleteButton.Enabled = selections[2].SelectedItem != null;
            deleteButton.Text = "Delete";
            deleteButton.Click += DeleteMatch;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem remover a partida.
            Close();
        }

        private void ChampionshipSelected(object sender, EventArgs e)
        {
            // Atualiza os torneios disponíveis e limpa seleções dependentes.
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
            // Lista as partidas do torneio escolhido.
            selections[2].DataSource = null;
            Tournament tournament = selections[1].SelectedItem as Tournament;
            if (tournament != null)
            {
                selections[2].DataSource = tournament.Matchs;
                selections[2].DisplayMember = "ID";
            }
            selections[2].SelectedIndex = -1;
            selections[2].Enabled = tournament != null;
            deleteButton.Enabled = false;
        }

        private void DeleteMatch(object sender, EventArgs e)
        {
            // Remove a partida do torneio e liberta o ID se deixou de ser usado.
            Tournament tournament = selections[1].SelectedItem as Tournament;
            Match match = selections[2].SelectedItem as Match;
            if (tournament == null || match == null)
                return;

            tournament.Matchs.Remove(match);
            if (!DataBase.Championships.Exists(c => c.Tournaments.Exists(t => t.Matchs.Exists(existing => existing.ID == match.ID))))
                DataBase.MatchersIDs.Remove(match.ID);
            Close();
        }
    }
}
