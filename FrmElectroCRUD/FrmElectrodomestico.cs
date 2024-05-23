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


namespace FrmElectroCRUD
{
    public partial class FrmElectrodomestico : Form
    {
      
        public FrmElectrodomestico()
        {
            InitializeComponent();
           
        }

        protected virtual void btnAceptar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
          // para checkbox es .Checked
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.Cancel; // mensajito?, no se quiso hacer virtual
        }
    }
}
