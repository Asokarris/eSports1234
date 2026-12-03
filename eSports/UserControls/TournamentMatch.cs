using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports.UserControls
{
    public partial class TournamentMatch : UserControl
    {
        public event EventHandler MatchClicked;
        public Match MatchData { get; private set; }

        public TournamentMatch()
        {
            // Inicializa o cartão de uma vaga do bracket e torna os seus elementos clicáveis.
            InitializeComponent();
            Cursor = Cursors.Hand;
            WireClickHandlers(this);
        }

        private void WireClickHandlers(Control control)
        {
            // Propaga o evento de clique de cada elemento interno para o cartão da partida.
            control.Cursor = Cursors.Hand;
            control.Click += (sender, e) => MatchClicked?.Invoke(this, EventArgs.Empty);
            foreach (Control child in control.Controls)
                WireClickHandlers(child);
        }

        private void TournamentMatch_Load(object sender, EventArgs e)
        {
            // Divide o cartão em duas metades e aplica as cores das equipas.
            splitContainer1.SplitterDistance = splitContainer1.Height / 2;
            splitContainer1.Panel1.BackColor = Color.LightBlue;
            splitContainer1.Panel2.BackColor = Color.PaleVioletRed;
        }

        public void InsertTeams(Match match)
        {
            // Mostra equipas e resultados da partida associada a esta vaga do bracket.
            MatchData = match;
            lblTeamA.Text = match.TeamHouse != null ? match.TeamHouse.Name : "TBD";
            lblTeamB.Text = match.TeamVisitor != null ? match.TeamVisitor.Name : "TBD";
            lblResultA.Text = match.ResultTeamHouse.ToString();
            lblResultB.Text = match.ResultTeamVisitor.ToString();
            lblResultA.Left = splitContainer1.Panel1.Width - lblResultA.Width;
            lblResultB.Left = splitContainer1.Panel2.Width - lblResultB.Width;
        }
    }
}
