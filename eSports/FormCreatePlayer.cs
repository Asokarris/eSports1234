using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Xml;
using eSports.Methods;

namespace eSports
{
    public partial class FormCreatePlayer : Form
    {
        private TextBox txtScores;

        public FormCreatePlayer()
        {
            // Prepara os campos adicionais para as pontuações do jogador.
            InitializeComponent();
            Label scoresLabel = new Label { AutoSize = true, Location = new System.Drawing.Point(12, 139), Text = "Scores (0-100, comma separated)" };
            txtScores = new TextBox { Location = new System.Drawing.Point(12, 158), Size = new System.Drawing.Size(266, 22) };
            Controls.Add(scoresLabel);
            Controls.Add(txtScores);
            UiTheme.Apply(this);
        }


        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Valida os dados do jogador, cria o registo e limpa o formulário após sucesso.
            bool id = checkID();
            bool name = checkName();
            bool age = checkAge();
            bool nickname = checkNickName();

            // Keep what the user typed if anything is invalid.
            if (!(id && name && age && nickname))
                return;

            int newId = int.Parse(txtID.Text.Trim());
            if (DataBase.PlayersIDs.Exists(p => p.ID == newId))
            {
                erpErrors.SetError(txtID, "A player with this ID already exists");
                return;
            }

            List<int> scores = new List<int>();
            if (!string.IsNullOrWhiteSpace(txtScores.Text))
            {
                foreach (string value in txtScores.Text.Split(','))
                {
                    int score;
                    if (!int.TryParse(value.Trim(), out score) || score < 0 || score > 100)
                    {
                        MessageBox.Show("Scores must be whole numbers from 0 to 100, separated by commas.", "Invalid scores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    scores.Add(score);
                }
            }

            Player player = new Player(newId, txtName.Text.Trim(), txtNickName.Text.Trim(), (int)nudAge.Value);
            player.Points = scores;

            txtID.Text = "";
            txtName.Text = "";
            txtNickName.Text = "";
            txtScores.Text = "";
            nudAge.Value = nudAge.Minimum;
            txtID.Focus();
        }

        bool checkID()
        {
            // Confirma que o ID introduzido é um número inteiro.
            if (txtID.Text.Trim() == "")
            {
                erpErrors.SetError(txtID, "ID cannot be empty");
                return false;
            }
            else if (!int.TryParse(txtID.Text.Trim(), out _))
            {
                erpErrors.SetError(txtID, "ID must be a valid integer");
                return false;
            }
            else
            {
                erpErrors.SetError(txtID, "");
                return true;
            }
        }

        bool checkName()
        {
            // Impede a criação de jogadores sem nome.
            if (txtName.Text.Trim() == "")
            {
                erpErrors.SetError(txtName, "Name cannot be empty");
                return false;
            }
            else
            {
                erpErrors.SetError(txtName, "");
                return true;
            }
        }

        bool checkAge()
        {
            // Verifica se a idade respeita o intervalo permitido pela aplicação.
            if (nudAge.Value < 15 || nudAge.Value > 45)
            {
                erpErrors.SetError(nudAge, "Age must be between 15 and 45");
                return false;
            }
            else
            {
                erpErrors.SetError(nudAge, "");
                return true;
            }
        }

        bool checkNickName()
        {
            // Impede a criação de jogadores sem nickname.
            if(txtNickName.Text.Trim() == "")
            {
                erpErrors.SetError(txtNickName, "Nickname cannot be empty");
                return false;
            }
            else
            {
                erpErrors.SetError(txtNickName, "");
                return true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        { 
            // Fecha o formulário sem guardar os dados introduzidos.
            this.Close();
        }
    }
}
