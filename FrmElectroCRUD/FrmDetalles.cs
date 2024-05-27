using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace FrmElectroCRUD
{
    public partial class FrmDetalles : Form
    {
        public FrmDetalles(string detalle)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.richTextBoxDetalles.Text = detalle;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
