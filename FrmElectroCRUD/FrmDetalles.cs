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
        protected Cocina cocina;

        public Cocina Cocina
        {
            get { return this.cocina; }
            set { this.cocina = value; }
        }

        protected Deposito deposito;

        public Deposito Deposito
        {
            get { return deposito; }
            set { deposito = value; }
        }

        public FrmDetalles(string detalle)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.richTextBoxDetalles.Text = detalle;
        }


        private void listBoxDetalles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void richTextBoxDetalles_TextChanged(object sender, EventArgs e)
        {

        }








        //  ((FrmMenu)Owner).GetListBoxAgregados();
    }
}
