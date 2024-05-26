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
    public partial class FrmMicroondas : FrmElectrodomestico
    {
        protected Microondas microondas;
        public Microondas Microondas
        {
            get { return this.microondas; }
        }
        public FrmMicroondas()
        {
            InitializeComponent();
        }

        public FrmMicroondas(Microondas micro) : this ()
        {
            microondas = micro;
            this.txtNombre.Text = micro.Nombre;
            this.txtPrecio.Text = micro.Precio.ToString();
            this.txtPotencia.Text = micro.Potencia.ToString();
            this.txtCapacidad.Text = micro.Capacidad.ToString();
            this.checkBoxTieneLuz.Checked = micro.TieneLuzInterior;
            this.checkBoxGrill.Checked = micro.GrillElectrico;
        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() == true)
            {
                string nombre = this.txtNombre.Text;

                double precio = double.Parse(this.txtPrecio.Text);

                int potencia = int.Parse(this.txtPotencia.Text);

                double capacidad = double.Parse(this.txtCapacidad.Text);

                this.microondas = new Microondas(nombre, precio, potencia, capacidad, this.checkBoxTieneLuz.Checked, this.checkBoxGrill.Checked);

                base.btnAceptar_Click(sender, e);
            }
            
        }
    }
}
