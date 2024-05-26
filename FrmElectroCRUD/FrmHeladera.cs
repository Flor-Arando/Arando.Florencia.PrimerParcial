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
    public partial class FrmHeladera : FrmElectrodomestico
    {
        protected Heladera heladera;
        public Heladera Heladera
        {
            get { return this.heladera; }
        }

        public CheckBox GetCheckBoxDispenser()
        {
            return this.checkBoxDispenser;
        }
        
        public CheckBox GetCheckBoxLuzI()
        {
            return this.checkBoxTieneLuz;
        }
        public FrmHeladera()
        {
            InitializeComponent();
        }

        public FrmHeladera(Heladera hel) : this()
        {
            heladera = hel;
            this.txtNombre.Text = hel.Nombre;
            this.txtPrecio.Text = hel.Precio.ToString();
            this.txtPotencia.Text = hel.Potencia.ToString();
            this.txtCapacidad.Text = hel.Capacidad.ToString();
            this.checkBoxDispenser.Checked = hel.TieneDispenserDeAgua;
            this.checkBoxTieneLuz.Checked = hel.LuzInterior;
        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() == true) 
            {
                string nombre = this.txtNombre.Text;

                double precio = double.Parse(this.txtPrecio.Text);

                int potencia = int.Parse(this.txtPotencia.Text);

                double capacidad = double.Parse(this.txtCapacidad.Text);

                this.heladera = new Heladera(nombre, precio, potencia, capacidad, this.checkBoxDispenser.Checked, this.checkBoxTieneLuz.Checked);

                base.btnAceptar_Click(sender, e);
            }

            
        }
    }
}
