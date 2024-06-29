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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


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
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Valida los campos de texto que escribe el usuario. 
        /// </summary>
        /// <returns></returns>
        public bool ValidarTextBoxes()
        {
            bool esValido = true;
            int i;
            double e;

            string mensaje = "no puede estar vacío, ser un texto ó un número negativo.";

            if (int.TryParse(txtNombre.Text, out i) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show($"Nombre no puede estar vacío o ser solamente un número.");
                esValido = false;
            }

            if ((!double.TryParse(txtPrecio.Text, out e)) || (double.IsNegative(double.Parse(txtPrecio.Text))))
            {

                MessageBox.Show($"Precio {mensaje}");
                esValido = false;
            }
           
            if ((!int.TryParse(txtPotencia.Text, out i)) || int.Parse(txtPotencia.Text) < 0)
            {
                MessageBox.Show($"Potencia {mensaje}");
                esValido = false;
            }

            if ((!double.TryParse(txtCapacidad.Text, out e)) || (double.IsNegative(double.Parse(txtCapacidad.Text))))
            {
                MessageBox.Show($"Capacidad {mensaje}");
                esValido = false;
            }

            return esValido;
        }
    }
}
