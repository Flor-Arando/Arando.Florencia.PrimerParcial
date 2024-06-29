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
    public partial class FrmLicuadora : FrmElectrodomestico
    {
        protected Licuadora licuadora;
        public Licuadora Licuadora
        {
            get { return this.licuadora; }
        }
        public FrmLicuadora()
        {
            InitializeComponent();
        }

        public FrmLicuadora(Licuadora lic) : this()
        {
            licuadora = lic;
            this.txtNombre.Text = lic.Nombre;
            this.txtPrecio.Text = lic.Precio.ToString();
            this.txtPotencia.Text = lic.Potencia.ToString();
            this.txtCapacidad.Text = lic.Capacidad.ToString();
            this.checkBoxPulsador.Checked = lic.TienePulsador;
            this.txtBoxCantVelocidad.Text = lic.CantVelocidades.ToString();           
        }
        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() && ValidarNiveles())
            {
                this.licuadora = new Licuadora(0,"Licuadora",this.txtNombre.Text, double.Parse(this.txtPrecio.Text), int.Parse(this.txtPotencia.Text), double.Parse(this.txtCapacidad.Text), 
                                                checkBoxPulsador.Checked, int.Parse(txtBoxCantVelocidad.Text));

                base.btnAceptar_Click(sender, e);               
            }           
        }

        public bool ValidarNiveles()
        {
            bool esValido = true;
            int i;
            string mensaje = "No puede estar vacío, ser un texto ó un número negativo.";

            if ((!int.TryParse(txtBoxCantVelocidad.Text, out i)) || int.Parse(txtBoxCantVelocidad.Text) < 0)
            {
                MessageBox.Show($"Nivel {mensaje}");
                esValido = false;
            }
            return esValido;
        }




    }
}
