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
    public partial class FormAddPlayerToTeam : Form
    {
        public FormAddPlayerToTeam()
        {
            // Inicializa os seletores para associar um jogador livre a uma equipa.
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void FormAddPlayerToTeam_Load(object sender, EventArgs e)
        {
            // Carrega os campeonatos e prepara os seletores dependentes.
            cbbChampionship.DataSource = DataBase.Championships;
            cbbChampionship.DisplayMember = "Name";
            EnableComboBoxes();
        }

        void EnableAddButton()
        {
            // Permite adicionar apenas quando campeonato, torneio, equipa e jogador estão escolhidos.
            ibtnAdd.Enabled = cbbChampionship.SelectedItem != null && cbbTournament.SelectedItem != null && cbbTeam.SelectedItem != null && cbbPlayer.SelectedItem != null;
        }
        void EnableComboBoxes()
        {
            // Ativa cada seletor só depois de a seleção anterior estar definida.
            cbbTournament.Enabled = cbbChampionship.SelectedItem != null;
            cbbTeam.Enabled = cbbTournament.SelectedItem != null;
            cbbPlayer.Enabled = cbbTeam.SelectedItem != null;

            EnableAddButton();
        }

        private void cbbChampionship_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Atualiza a lista de torneios ao mudar de campeonato.
            cbbTournament.DataSource = null;
            cbbTournament.DataSource = cbbChampionship.SelectedItem as Championship != null ? (cbbChampionship.SelectedItem as Championship).Tournaments : null;
            cbbTournament.DisplayMember = "Name";
            cbbTournament.SelectedIndex = -1;
            EnableComboBoxes();
        }

        private void cbbTournament_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Mostra apenas as equipas pertencentes ao torneio selecionado.
            cbbTeam.DataSource = null;
            cbbTeam.DataSource = cbbTournament.SelectedItem as Tournament != null ? (cbbTournament.SelectedItem as Tournament).Teams : null;
            cbbTeam.DisplayMember = "Name";
            cbbTeam.SelectedIndex = -1;
            EnableComboBoxes();
        }

        private void cbbTeam_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lista jogadores ainda não inscritos em nenhuma equipa deste torneio.
            cbbPlayer.DataSource = null;
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            if (tournament != null && cbbTeam.SelectedItem != null)
            {
                // Um jogador só pode representar uma equipa no torneio, por isso filtramos todos os plantéis do torneio.
                List<int> assignedPlayerIds = (tournament.Teams ?? new List<Team>())
                    .Where(team => team != null)
                    .SelectMany(team => team.Players ?? new List<Player>())
                    .Where(player => player != null)
                    .Select(player => player.ID)
                    .Distinct()
                    .ToList();
                cbbPlayer.DataSource = DataBase.PlayersIDs
                    .Where(player => player != null && !assignedPlayerIds.Contains(player.ID))
                    .ToList();
            }
            cbbPlayer.DisplayMember = "NickName";
            cbbPlayer.SelectedIndex = -1;
            EnableComboBoxes();
        }

        private void cbbPlayer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reavalia o botão de associação depois de escolher um jogador.
            EnableComboBoxes();
        }

        private void ibtnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o formulário sem associar o jogador.
            this.Close();
        }

        private void ibtnAdd_Click(object sender, EventArgs e)
        {
            // Adiciona uma cópia do jogador selecionado ao plantel da equipa.
            Team team = cbbTeam.SelectedItem as Team;
            Player player = cbbPlayer.SelectedItem as Player;
            if (team == null || player == null)
                return;

            team.Players.Add(new Player(player));
            Close();
        }
    }
}
