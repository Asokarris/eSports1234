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
    public partial class MatchShowcase : UserControl
    {
        private Match MatchData;
        private bool playersPopulated;
        public MatchShowcase(Match match)
        {
            // Guarda a partida que será apresentada e prepara os participantes.
            MatchData = match;
            InitializeComponent();
            splitContainer1.Panel2.SizeChanged += (sender, e) => PositionTeamBLabel();
            PositionTeamBLabel();
            PopulatePlayers();
        }

        private void MatchShowcase_Load(object sender, EventArgs e)
        {
            // Garante que os dados da partida são apresentados quando o controlo é carregado.
            PopulatePlayers();
        }

        private void PositionTeamBLabel()
        {
            // Mantém o nome da equipa visitante alinhado à esquerda do seu painel após redimensionamentos.
            lblTeamB.Location = new Point(6, 9);
        }

        private void PopulatePlayers()
        {
            // Preenche os nomes das equipas e os cartões dos jogadores apenas uma vez.
            if (playersPopulated || MatchData == null)
                return;
            playersPopulated = true;

            lblTeamA.Text = MatchData.TeamHouse == null ? "TBD" : MatchData.TeamHouse.Name;
            lblTeamB.Text = MatchData.TeamVisitor == null ? "TBD" : MatchData.TeamVisitor.Name;
            PositionTeamBLabel();
            int playerRows = Math.Max(
                MatchData.TeamHouse == null || MatchData.TeamHouse.Players == null ? 0 : MatchData.TeamHouse.Players.Count,
                MatchData.TeamVisitor == null || MatchData.TeamVisitor.Players == null ? 0 : MatchData.TeamVisitor.Players.Count);
            // Reserva espaço para o plantel maior antes de o cartão pai calcular a sua altura.
            Height = Math.Max(303, splitContainer1.Top + 28 + playerRows * 64 + 20);

            Point startPosition = new Point(6, 28);
            int ctrls = splitContainer1.Panel1.Controls.Count;
            foreach (Player player in MatchData.TeamHouse == null || MatchData.TeamHouse.Players == null
                ? new List<Player>() : MatchData.TeamHouse.Players)
            {
                MatchPlayer control = new MatchPlayer();
                control.InsetPlayerInfo(player.NickName, 9, "Role");
                Point position = startPosition;
                position.Y += 64 * (splitContainer1.Panel1.Controls.Count - ctrls);
                control.Location = position;
                splitContainer1.Panel1.Controls.Add(control);
            }

            ctrls = splitContainer1.Panel2.Controls.Count;
            foreach (Player player in MatchData.TeamVisitor == null || MatchData.TeamVisitor.Players == null
                ? new List<Player>() : MatchData.TeamVisitor.Players)
            {
                MatchPlayer control = new MatchPlayer();
                control.InsetPlayerInfo(player.NickName, 9, "Role");
                Point position = startPosition;
                position.Y += 64 * (splitContainer1.Panel2.Controls.Count - ctrls);
                control.Location = position;
                splitContainer1.Panel2.Controls.Add(control);
            }
        }
    }
}
