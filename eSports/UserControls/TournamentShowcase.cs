using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using Color = System.Drawing.Color;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using System.Reflection.Emit;
using System.Collections.ObjectModel;

namespace eSports.UserControls
{
    public partial class TournamentShowcase : UserControl
    {
        private readonly List<List<TournamentMatch>> RoundMatches = new List<List<TournamentMatch>>();
        private Tournament Tournament;
        public event EventHandler MatchesChanged;

        public TournamentShowcase()
        {
            // Inicializa um bracket vazio que pode receber um torneio posteriormente.
            InitializeComponent();
            this.Invalidate();
        }

        public void InsertTournament(Tournament tournament)
        {
            // Define o torneio atual e desenha o bracket com as suas equipas.
            Tournament = tournament;
            DrawTournamentMatches(tournament.Teams);
        }

        public TournamentShowcase(Tournament tournament)
        {
            // Inicializa o bracket diretamente com o torneio fornecido.
            Tournament = tournament;
            InitializeComponent();
            this.Invalidate();
            DrawTournamentMatches(tournament.Teams);
        }
        private void DrawTournamentMatches(List<Team> teams)
        {
            // O bracket precisa de pelo menos duas equipas; assim evitamos calcular o logaritmo de zero.
            if (teams == null || teams.Count < 2)
                return;

            // O tamanho do bracket é arredondado para a potência de dois seguinte; as vagas restantes são isenções.
            int byes = (int)Math.Pow(2, Math.Ceiling(Math.Log(teams.Count(), 2))) - teams.Count();
            int teamsRound = teams.Count();
            int bracketSize = (int)Math.Pow(2, Math.Ceiling(Math.Log(teams.Count(), 2)));
            if (byes != 0)
                teamsRound -= byes;
            
            string roundName = "";
            int left = 0;
            int gap = 20;
            int matchHeight = 80;
            int round = 0;
            while (bracketSize > 1)
            {

                List<TournamentMatch> matches = new List<TournamentMatch>();

                // Cada coluna representa uma ronda; os nomes ajudam a identificar visualmente a fase do torneio.
                switch (bracketSize)
                {
                    case 2: 
                        roundName = "Final";
                        break;
                    case 4:
                        roundName = "Semifinals";
                        break;
                    case 8: 
                        roundName = "Quarterfinals";
                        break;
                    default:
                        roundName = $"Round of {bracketSize/2}";
                        break;
                }
                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
                lbl.Text = roundName;
                lbl.Left = left + (200 - lbl.Width) / 2;
                this.Controls.Add(lbl);
                int top = gap + matchHeight;
                int i2 = 0;
                // As equipas que recebem isenção avançam sem criar uma partida nesta primeira ronda.
                if (byes > 0)
                {
                    for (int i = 0; i < teams.Count - byes; i += 2)
                    {
                        TournamentMatch match = new TournamentMatch();
                        match.MatchClicked += BracketMatch_Click;
                        match.Left = left;
                        if (round == 0)
                            match.Top = top * matches.Count + 40;
                        else
                        {
                            if (RoundMatches[round - 1].Count > i2 + 1)
                            {
                                top = (RoundMatches[round - 1][i2].Top + RoundMatches[round - 1][i2 + 1].Top) / 2;
                            }
                            else if (RoundMatches[round - 1].Count > i2)
                            {
                                top = RoundMatches[round - 1][i2].Top;
                            }
                            else
                            {
                                top = matches[0].Top * 2 + gap;
                            }
                            match.Top = top;
                            i2 += 2;
                        }
                        this.Controls.Add(match);
                        matches.Add(match);
                    }
                    byes = -1;
                }
                else
                {
                    for (int i = 0; i < bracketSize; i += 2)
                    {
                        TournamentMatch match = new TournamentMatch();
                        match.MatchClicked += BracketMatch_Click;
                        match.Left = left;
                        if (round == 0)
                            match.Top = top * matches.Count + 40;
                        else
                        {
                            if (RoundMatches[round - 1].Count > i2 + 1)
                            {
                                // Usa o ponto médio das partidas anteriores para alinhar visualmente esta fase.
                                top = (RoundMatches[round - 1][i2].Top + RoundMatches[round - 1][i2 + 1].Top) / 2;
                            }
                            else if (RoundMatches[round - 1].Count > i2)
                            {
                                top = RoundMatches[round - 1][i2].Top;
                            }
                            else
                            {
                                top = matches.Last().Bottom + gap;
                            }
                            match.Top = top;
                            i2 += 2;
                        }
                        this.Controls.Add(match);
                        matches.Add(match);
                    }
                }

                RoundMatches.Add(matches);
                bracketSize /= 2;
                left += 240;
                round++;
            }
            InsertMatches(Tournament);
            int contentWidth = Controls.Count == 0 ? 0 : Controls.Cast<Control>().Max(control => control.Right);
            int contentHeight = Controls.Count == 0 ? 0 : Controls.Cast<Control>().Max(control => control.Bottom);
            AutoScrollMinSize = new Size(contentWidth + 20, contentHeight + 20);
            Invalidate();
        }

        private void BracketMatch_Click(object sender, EventArgs e)
        {
            // Abre a criação/edição da partida correspondente à vaga clicada no bracket.
            TournamentMatch selectedBracketMatch = sender as TournamentMatch;
            if (selectedBracketMatch == null || Tournament == null)
                return;

            Match selectedMatch = selectedBracketMatch.MatchData;
            if (selectedMatch != null)
            {
                DialogResult answer = MessageBox.Show(
                    "Changing an existing match is not recommended because it may affect the correct bracket order. Continue?",
                    "Change bracket match", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes)
                    return;
            }

            using (FormAddMatchToTournament form = new FormAddMatchToTournament(Tournament, selectedMatch))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RebuildBracket();
                    MatchesChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void RebuildBracket()
        {
            // Descarta os elementos antigos e redesenha o bracket após alterar uma partida.
            while (Controls.Count > 0)
            {
                Control oldControl = Controls[0];
                Controls.RemoveAt(0);
                oldControl.Dispose();
            }
            RoundMatches.Clear();
            AutoScrollMinSize = Size.Empty;
            DrawTournamentMatches(Tournament == null ? null : Tournament.Teams);
        }

        private void InsertMatches(Tournament tournament)
        {
            // Associa as partidas ordenadas às vagas disponíveis nas rondas do bracket.
            if (tournament == null || tournament.Matchs == null)
                return;

            // As partidas são ordenadas por data numa cópia, sem alterar a lista original do torneio.
            List<Match> matches = tournament.Matchs.OrderBy(x => x.DateMatch).ToList();
            // A ordem cronológica determina as vagas preenchidas no bracket, da primeira ronda até à final.
            foreach(List<TournamentMatch> match in RoundMatches)
            {
                foreach (TournamentMatch matchControl in match)
                {
                    if (matches.Count > 0)
                    {
                        Match m = matches[0];
                        matchControl.InsertTeams(m);
                        matches.RemoveAt(0);
                    }
                }
            }
        }


        void Connect(Graphics g, Control a, Control b)
        {
            // Desenha a ligação visual entre uma partida e a vaga da ronda seguinte.
            int midX = (a.Right + b.Left) / 2;
            using (Pen pen = new Pen(Color.Black, 3))
            {
                g.DrawLines(pen, new[] {
                new Point(a.Right, a.Top + a.Height / 2),
                new Point(midX, a.Top + a.Height / 2),
                new Point(midX, b.Top + b.Height / 2),
                new Point(b.Left, b.Top + b.Height / 2)
                });
            }
            
        }

        private void TournamentShowcase_Paint(object sender, PaintEventArgs e)
        {
            // Desenha todas as ligações entre rondas para mostrar o percurso até à final.
            for (int i = 0; i < RoundMatches.Count()-1; i++)
            {
                // Cada par de partidas da ronda atual converge para uma vaga na ronda seguinte.
                int i2 = 0;
                int count = 0;
                foreach (TournamentMatch match in RoundMatches[i])
                {
                    if (i2 >= RoundMatches[i + 1].Count)
                        break;
                    Connect(e.Graphics, match, RoundMatches[i + 1][i2]);
                    if (count % 2 == 1)
                        i2++;
                    count++;
                }
            }
        }

    }
}
