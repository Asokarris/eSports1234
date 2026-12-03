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
    public partial class FormDeleteChampionship : Form
    {
        private ComboBox[] selections;
        private Button deleteButton;

        public FormDeleteChampionship()
        {
            // Carrega os campeonatos e configura o comando de remoção.
            InitializeComponent();
            UiTheme.Apply(this);
            selections = new[] { cbbChampionship };
            deleteButton = btnDelete;
            selections[0].DataSource = DataBase.Championships;
            selections[0].DisplayMember = "Name";
            selections[0].SelectedIndex = -1;
            selections[0].SelectedIndexChanged += (sender, e) => deleteButton.Enabled = selections[0].SelectedItem != null;
            deleteButton.Text = "Delete";
            deleteButton.Click += DeleteChampionship;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o diálogo sem remover o campeonato.
            Close();
        }

        private void DeleteChampionship(object sender, EventArgs e)
        {
            // Remove o campeonato e limpa os IDs de objetos que já não estejam em uso.
            Championship championship = selections[0].SelectedItem as Championship;
            if (championship == null)
                return;

            DataBase.Championships.Remove(championship);
            foreach (Tournament tournament in championship.Tournaments)
            {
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
            }
            Close();
        }
    }
}
