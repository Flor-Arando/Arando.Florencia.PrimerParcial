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
    public partial class FrmTostadora : FrmElectrodomestico
    {
        protected Tostadora tostadora;
        public Tostadora Tostadora
        {
            get { return this.tostadora; }
        }
        public FrmTostadora()
        {
            InitializeComponent();
        }

        public FrmTostadora(Tostadora t) : this()
        {
            tostadora = t;
            this.txtNombre.Text = t.Nombre;
            this.txtPrecio.Text = t.Precio.ToString();
            this.txtPotencia.Text = t.Potencia.ToString();
            this.txtCapacidad.Text = t.Capacidad.ToString();
            this.checkBoxRanuras.Checked = t.TieneRanuras;
            this.txtBoxCantNiveles.Text = t.CantNiveles.ToString();
        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() && ValidarNiveles())
            {
                string nombre = this.txtNombre.Text;

                double precio = double.Parse(this.txtPrecio.Text);

                int potencia = int.Parse(this.txtPotencia.Text);

                double capacidad = double.Parse(this.txtCapacidad.Text);

                this.tostadora = new Tostadora(nombre, precio, potencia, capacidad, this.checkBoxRanuras.Checked, int.Parse(this.txtBoxCantNiveles.Text));

                base.btnAceptar_Click(sender, e);
            }               
        }

        public bool ValidarNiveles()
        {
            bool esValido = true;
            int i;
            string mensaje = "no puede estar vacío, ser un texto ó un número negativo.";

            if ((!int.TryParse(txtBoxCantNiveles.Text, out i)) || int.Parse(txtBoxCantNiveles.Text) < 0)
            {
                MessageBox.Show($"Nivel {mensaje}");
                esValido = false;
            }
            return esValido;
        }
    }
}
