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
    public partial class FrmHeladeraConFreezer : FrmHeladera
    {
        protected HeladeraConFreezer heladeraConFreezer;
        public HeladeraConFreezer HeladeraConFreezer
        {
            get { return this.heladeraConFreezer; }
        }

       public FrmHeladeraConFreezer()
        {
            InitializeComponent();
        }

        public FrmHeladeraConFreezer(HeladeraConFreezer heladeraFreezer) : this ()
        {
            heladeraConFreezer = heladeraFreezer;
            this.txtNombre.Text = heladeraFreezer.Nombre;
            this.txtPrecio.Text = heladeraFreezer.Precio.ToString();
            this.txtPotencia.Text = heladeraFreezer.Potencia.ToString();
            this.txtCapacidad.Text = heladeraFreezer.Capacidad.ToString();
            this.GetCheckBoxDispenser().Checked = heladeraFreezer.TieneDispenserDeAgua;
            this.GetCheckBoxLuzI().Checked = heladeraFreezer.LuzInterior;
            this.checkBoxFHielo.Checked = heladeraFreezer.FabricaHielo;
            this.checkBoxNoFrost.Checked = heladeraFreezer.NoFrost;
        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if(ValidarTextBoxes())
            {
                this.heladeraConFreezer = new HeladeraConFreezer(0, "HeladeraConFreezer", this.txtNombre.Text, double.Parse(this.txtPrecio.Text), int.Parse(this.txtPotencia.Text),
                    double.Parse(this.txtCapacidad.Text), GetCheckBoxDispenser().Checked, GetCheckBoxLuzI().Checked,
                    this.checkBoxFHielo.Checked, this.checkBoxNoFrost.Checked);
               
                base.btnAceptar_Click(sender, e);
            }
            
        }
    }
}
