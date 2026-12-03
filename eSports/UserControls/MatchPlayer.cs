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
    public partial class MatchPlayer : UserControl
    {
        public MatchPlayer()
        {
            // Inicializa o cartão reutilizável de informações de um jogador.
            InitializeComponent();
        }
        public void InsertPlayerInfo(Image avatar, string nickname, int level, string role)
        {
            // Preenche o cartão com avatar, nickname, nível e função do jogador.
            pcbAvatar.Image = avatar;
            lblNickname.Text = nickname;
            lblLevel.Text = "Level:" + level.ToString();
            lblRole.Text = "Role:" + role;
        }

        public void InsetPlayerInfo(string nickname, int level, string role)
        {
            // Apresenta os dados do jogador sem avatar, usando toda a largura do cartão.
            splitContainer1.Panel1Collapsed = true;
            this.Width = splitContainer1.Panel2.Width;
            lblNickname.Text = nickname;
            lblLevel.Text = "Level:" + level.ToString();
            lblRole.Text = "Role:" + role;
        }
    }
}
