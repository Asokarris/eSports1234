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
    public partial class FormCreateTeam : Form
    {
        private readonly Championship initialChampionship;
        private ComboBox cbbChampionship;
        private ComboBox cbbTournament;

        public FormCreateTeam() : this(null)
        {
            // Permite abrir o formulário sem uma seleção de campeonato predefinida.
        }

        public FormCreateTeam(Championship championship)
        {
            // Guarda a seleção inicial e prepara os seletores dependentes de campeonato e torneio.
            initialChampionship = championship;
            InitializeComponent();

            ClientSize = new System.Drawing.Size(407, 185);
            btnCreate.Location = new System.Drawing.Point(254, 145);
            btnCancel.Location = new System.Drawing.Point(322, 145);

            Label championshipLabel = new Label { AutoSize = true, Location = new System.Drawing.Point(11, 57), Text = "Championship:" };
            cbbChampionship = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new System.Drawing.Point(105, 54), Size = new System.Drawing.Size(291, 21) };
            Label tournamentLabel = new Label { AutoSize = true, Location = new System.Drawing.Point(11, 91), Text = "Tournament:" };
            cbbTournament = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new System.Drawing.Point(88, 88), Size = new System.Drawing.Size(308, 21) };
            cbbChampionship.SelectedIndexChanged += ChampionshipSelected;
            cbbTournament.SelectedIndexChanged += TournamentSelected;
            Controls.Add(championshipLabel);
            Controls.Add(cbbChampionship);
            Controls.Add(tournamentLabel);
            Controls.Add(cbbTournament);
            btnCreate.Click += CreateTeam;
            UiTheme.Apply(this);
        }

        private void FormCreateTeam_Load(object sender, EventArgs e)
        {
            // Carrega os campeonatos e seleciona o torneio apenas depois de escolher o respetivo campeonato.
            cbbChampionship.DataSource = null;
            cbbChampionship.DataSource = DataBase.Championships;
            cbbChampionship.DisplayMember = "Name";
            if (initialChampionship != null)
                cbbChampionship.SelectedItem = DataBase.Championships.Find(item => item.ID == initialChampionship.ID);
            UpdateTournamentSelector();
        }

        private void ChampionshipSelected(object sender, EventArgs e)
        {
            // Atualiza a lista de torneios quando o campeonato selecionado muda.
            UpdateTournamentSelector();
        }

        private void TournamentSelected(object sender, EventArgs e)
        {
            // Ativa a criação apenas quando existe um torneio selecionado.
            btnCreate.Enabled = cbbTournament.SelectedItem != null;
        }

        private void UpdateTournamentSelector()
        {
            // Filtra os torneios pelo campeonato escolhido e limpa qualquer seleção anterior.
            Championship championship = cbbChampionship.SelectedItem as Championship;
            cbbTournament.DataSource = null;
            cbbTournament.DataSource = championship == null ? null : championship.Tournaments;
            cbbTournament.DisplayMember = "Name";
            btnCreate.Enabled = cbbTournament.SelectedItem != null;
        }

        private void CreateTeam(object sender, EventArgs e)
        {
            // Valida e regista uma equipa nova no torneio do campeonato selecionado.
            Championship championship = cbbChampionship.SelectedItem as Championship;
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            int id;
            if (championship == null || tournament == null || !int.TryParse(txtID.Text.Trim(), out id) || DataBase.TeamsIDs.Exists(team => team.ID == id))
            {
                MessageBox.Show("Select a tournament and enter a unique team ID.", "Invalid team", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Team name is required.", "Invalid name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string country = comboBoxCountrySelect1.SelectedRegion == null ? "" : comboBoxCountrySelect1.SelectedRegion.TwoLetterISORegionName;
            Team newTeam = new Team(id, name, country, new List<Player>());
            tournament.Teams.Add(newTeam);
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o formulário sem criar a equipa.
            this.Close();
        }
    }
}
