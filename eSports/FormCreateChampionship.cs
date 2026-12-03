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
    public partial class FormCreateChampionship : Form
    {
        public FormCreateChampionship()
        {
            // Inicializa os campos do campeonato e configura o botão de criação.
            InitializeComponent();
            btnCreate.Click += CreateChampionship;
            UiTheme.Apply(this);
        }

        private void CreateChampionship(object sender, EventArgs e)
        {
            // Valida o identificador e o nome antes de criar o campeonato.
            int id;
            if (!int.TryParse(txtID.Text.Trim(), out id) || DataBase.Championships.Exists(championship => championship.ID == id))
            {
                MessageBox.Show("Enter a valid championship ID that is not already in use.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Championship name is required.", "Invalid name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataBase.Championships.Add(new Championship(id, name, dtpYear.Value.Year, new List<Tournament>()));
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Fecha o formulário sem criar um campeonato.
            this.Close();
        }
    }
}
