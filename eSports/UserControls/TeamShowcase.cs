using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlagsISO;

namespace eSports.UserControls
{
    public partial class TeamShowcase : UserControl
    {
        public TeamShowcase()
        {
            // Inicializa o controlo que apresenta os detalhes de uma equipa.
            InitializeComponent();
        }

        private void TeamShowcase_Load(object sender, EventArgs e)
        {
            // Carrega a bandeira configurada para Portugal no cartão da equipa.
            pictureBox2.Image = FlagsISO.CountryFlagsISO.GetForCountry("PT", FlagSizes.Size_x_64);
        }
    }
}
