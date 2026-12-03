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
    public partial class FormDeletePlayer : Form
    {
        private ComboBox[] selections;
        private Button deleteButton;

        public FormDeletePlayer()
        {
            // Carrega os campeonatos e prepara os seletores para localizar jogadores.
            InitializeComponent();
            UiTheme.Apply(this);
            selections = new[] { cbbChampionship, cbbTournament, cbbTeam, cbbPlayer };
            deleteButton = btnDelete;
            selections[0].DataSource = DataBase.Championships;
            selections[0].DisplayMember = "Name";
            selections[0].SelectedIndex = -1;
            selections[0].SelectedIndexChanged += ChampionshipSelected;
            selections[1].SelectedIndexChanged += TournamentSelected;
            selections[2].SelectedIndexChanged += TeamSelected;
            selections[3].SelectedIndexChanged += (sender, e) => deleteButton.Enabled = selections[3].SelectedItem != null;
            deleteButton.Text = "Delete";
            deleteButton.Click += DeletePlayer;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem remover o jogador.
            Close();
        }

        private void ChampionshipSelected(object sender, EventArgs e)
        {
            // Atualiza os torneios e limpa as seleções de equipa e jogador.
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
            selections[3].DataSource = null;
            selections[2].Enabled = false;
            selections[3].Enabled = false;
            deleteButton.Enabled = false;
        }

        private void TournamentSelected(object sender, EventArgs e)
        {
            // Lista as equipas inscritas no torneio selecionado.
            selections[2].DataSource = null;
            Tournament tournament = selections[1].SelectedItem as Tournament;
            if (tournament != null)
            {
                selections[2].DataSource = tournament.Teams;
                selections[2].DisplayMember = "Name";
            }
            selections[2].SelectedIndex = -1;
            selections[2].Enabled = tournament != null;
            selections[3].DataSource = null;
            selections[3].Enabled = false;
            deleteButton.Enabled = false;
        }

        private void TeamSelected(object sender, EventArgs e)
        {
            // Carrega os jogadores pertencentes à equipa selecionada.
            selections[3].DataSource = null;
            Team team = selections[2].SelectedItem as Team;
            if (team != null)
            {
                selections[3].DataSource = team.Players;
                selections[3].DisplayMember = "NickName";
            }
            selections[3].SelectedIndex = -1;
            selections[3].Enabled = team != null;
            deleteButton.Enabled = false;
        }

        private void DeletePlayer(object sender, EventArgs e)
        {
            // Remove o jogador da equipa e limpa o registo se não existir noutra equipa.
            Team team = selections[2].SelectedItem as Team;
            Player player = selections[3].SelectedItem as Player;
            if (team == null || player == null)
                return;

            team.Players.Remove(player);
            if (!DataBase.Championships.Exists(c => c.Tournaments.Exists(t => t.Teams.Exists(existingTeam => existingTeam.Players.Exists(existingPlayer => existingPlayer.ID == player.ID)))))
                DataBase.PlayersIDs.RemoveAll(existing => existing.ID == player.ID);
            Close();
        }
    }
}
