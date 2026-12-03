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
using eSports.Classes;

namespace eSports
{
    public partial class FormCreateTourment : Form
    {
        private ComboBox cbbChampionship;

        public FormCreateTourment()
        {
            // Prepara os campos e associa o botão à criação de torneios.
            InitializeComponent();
            Label championshipLabel = new Label { AutoSize = true, Location = new System.Drawing.Point(9, 55), Text = "Championship:" };
            cbbChampionship = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new System.Drawing.Point(90, 52), Size = new System.Drawing.Size(180, 21) };
            Controls.Add(championshipLabel);
            Controls.Add(cbbChampionship);
            btnCreate.Click += CreateTournament;
            UiTheme.Apply(this);
        }

        private void FormCreateTourment_Load(object sender, EventArgs e)
        {
            // Carrega jogos e campeonatos para os seletores do formulário.
            cbbGames.DataSource = null;
            cbbGames.DataSource = DataBase.Games.ToList();
            cbbGames.DropDownStyle = ComboBoxStyle.DropDown;
            cbbChampionship.DataSource = DataBase.Championships;
            cbbChampionship.DisplayMember = "Name";
            btnCreate.Enabled = DataBase.Championships.Count > 0;
        }

        private void CreateTournament(object sender, EventArgs e)
        {
            // Valida os dados, regista jogos novos e associa o torneio ao campeonato.
            Championship championship = cbbChampionship.SelectedItem as Championship;
            int id;
            if (championship == null || !int.TryParse(txtID.Text.Trim(), out id) || DataBase.TournamentsIDs.Contains(id))
            {
                MessageBox.Show("Select a championship and enter a unique tournament ID.", "Invalid tournament", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = txtName.Text.Trim();
            string game = cbbGames.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(game))
            {
                MessageBox.Show("Tournament name and game are required.", "Invalid tournament", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DataBase.Games.Exists(existing => string.Equals(existing, game, StringComparison.OrdinalIgnoreCase)))
                DataBase.Games.Add(game);

            Tournament tournament = new Tournament(id, name, game, new List<Team>(), new List<Match>());
            tournament.Layout = MatchLayoutPresets.ForGame(game);
            championship.Tournaments.Add(tournament);
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o formulário sem criar o torneio.
            this.Close();
        }
    }
}
