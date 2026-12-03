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
    public partial class FormAddMatchToTournament : Form
    {
        private readonly Tournament targetTournament;
        private readonly Match matchBeingEdited;

        public FormAddMatchToTournament() : this(null, null)
        {
            // Abre o formulário no modo normal, sem torneio ou partida pré-selecionados.
        }

        public FormAddMatchToTournament(Tournament tournament, Match match)
        {
            // Guarda o torneio e a partida opcionais para abrir o formulário em modo de criação ou edição.
            targetTournament = tournament;
            matchBeingEdited = match;
            InitializeComponent();
            Button removeButton = new Button
            {
                Location = new Point(8, 176),
                Size = new Size(105, 27),
                Text = "Remove match",
                Visible = match != null
            };
            removeButton.Click += RemoveMatch_Click;
            Controls.Add(removeButton);
            UiTheme.Apply(this);
        }

        private void FormAddMatchToTournament_Load(object sender, EventArgs e)
        {
            // Carrega os campeonatos e preenche as seleções quando o formulário é aberto a partir do bracket.
            cbbChampionship.DataSource = DataBase.Championships;
            cbbChampionship.DisplayMember = "Name";
            cbbChampionship.SelectedIndex = -1;

            if (targetTournament != null)
            {
                Championship championship = DataBase.Championships.Find(item => item.Tournaments != null && item.Tournaments.Contains(targetTournament));
                if (championship != null)
                {
                    cbbChampionship.SelectedItem = championship;
                    cbbTournament.SelectedItem = targetTournament;
                    cbbChampionship.Enabled = false;
                    cbbTournament.Enabled = false;
                    if (matchBeingEdited != null)
                    {
                        txtID.Text = matchBeingEdited.ID.ToString();
                        mtxtDate.Text = matchBeingEdited.DateMatch.ToString("MMddyyyy");
                        cbbTeamA.SelectedItem = matchBeingEdited.TeamHouse;
                        cbbTeamB.SelectedItem = matchBeingEdited.TeamVisitor;
                        nudPointsA.Value = Math.Max(nudPointsA.Minimum, Math.Min(nudPointsA.Maximum, matchBeingEdited.ResultTeamHouse));
                        nudPointsB.Value = Math.Max(nudPointsB.Minimum, Math.Min(nudPointsB.Maximum, matchBeingEdited.ResultTeamVisitor));
                        btnCreate.Text = "Save";
                        Text = "Change Tournament Match";
                    }
                }
            }
            UpdateControls();
        }

        private void cbbTournament_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Atualiza as equipas disponíveis assim que o utilizador escolhe um torneio.
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            List<Team> teams = tournament == null ? new List<Team>() : new List<Team>(tournament.Teams);
            cbbTeamA.DataSource = null;
            cbbTeamA.DataSource = new List<Team>(teams);
            cbbTeamA.DisplayMember = "Name";
            cbbTeamA.SelectedIndex = -1;
            cbbTeamB.DataSource = null;
            cbbTeamB.DataSource = teams;
            cbbTeamB.DisplayMember = "Name";
            cbbTeamB.SelectedIndex = -1;
            UpdateControls();
        }

        private void cbbChampionship_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limita a lista de torneios ao campeonato selecionado.
            cbbTournament.DataSource = null;
            Championship championship = cbbChampionship.SelectedItem as Championship;
            if (championship != null)
            {
                cbbTournament.DataSource = championship.Tournaments;
                cbbTournament.DisplayMember = "Name";
            }
            cbbTournament.SelectedIndex = -1;
            UpdateControls();
        }

        private void UpdateControls()
        {
            // Ativa os campos apenas quando as seleções necessárias estão completas e válidas.
            cbbChampionship.Enabled = targetTournament == null;
            cbbTournament.Enabled = targetTournament == null && cbbChampionship.SelectedItem != null;
            cbbTeamA.Enabled = cbbTournament.SelectedItem != null;
            cbbTeamB.Enabled = cbbTournament.SelectedItem != null;
            nudPointsA.Enabled = cbbTeamA.SelectedItem != null;
            nudPointsB.Enabled = cbbTeamB.SelectedItem != null;
            btnCreate.Enabled = cbbTournament.SelectedItem != null
                && cbbTeamA.SelectedItem != null
                && cbbTeamB.SelectedItem != null
                && !ReferenceEquals(cbbTeamA.SelectedItem, cbbTeamB.SelectedItem);
        }

        private void cbbSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Revalida o estado dos controlos após qualquer alteração de equipa.
            UpdateControls();
        }

        private void RemoveMatch_Click(object sender, EventArgs e)
        {
            // Remove a partida editada e limpa o registo do ID quando já não estiver em uso.
            if (matchBeingEdited == null || targetTournament == null)
                return;

            DialogResult answer = MessageBox.Show("Remove this match from the tournament?", "Remove match", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                return;

            targetTournament.Matchs.Remove(matchBeingEdited);
            if (!DataBase.Championships.Exists(championship =>
                (championship.Tournaments ?? new List<Tournament>()).Exists(tournament =>
                    (tournament.Matchs ?? new List<Match>()).Exists(match => match.ID == matchBeingEdited.ID))))
                DataBase.MatchersIDs.Remove(matchBeingEdited.ID);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem guardar alterações.
            Close();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Valida os dados e cria uma partida nova ou atualiza a partida em edição.
            Tournament tournament = cbbTournament.SelectedItem as Tournament;
            Team teamA = cbbTeamA.SelectedItem as Team;
            Team teamB = cbbTeamB.SelectedItem as Team;
            int id;
            DateTime date;
            if (tournament == null || teamA == null || teamB == null || ReferenceEquals(teamA, teamB))
                return;
            if (!int.TryParse(txtID.Text, out id)
                || (DataBase.MatchersIDs.Contains(id) && (matchBeingEdited == null || matchBeingEdited.ID != id)))
            {
                MessageBox.Show("Enter a valid match ID that is not already in use.", "Invalid match ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!DateTime.TryParse(mtxtDate.Text, out date))
            {
                MessageBox.Show("Enter a valid match date.", "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matchBeingEdited != null)
            {
                matchBeingEdited.DateMatch = date;
                matchBeingEdited.TeamHouse = teamA;
                matchBeingEdited.TeamVisitor = teamB;
                matchBeingEdited.ResultTeamHouse = (int)nudPointsA.Value;
                matchBeingEdited.ResultTeamVisitor = (int)nudPointsB.Value;
            }
            else
            {
                if (tournament.Matchs == null)
                    tournament.Matchs = new List<Match>();
                tournament.Matchs.Add(new Match(id, date, teamA, teamB, (int)nudPointsA.Value, (int)nudPointsB.Value));
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
