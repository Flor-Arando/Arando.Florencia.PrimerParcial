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
            this.txtNombre.Text = lic.nombre;
            this.txtPrecio.Text = lic.precio.ToString();
            this.txtPotencia.Text = lic.potencia.ToString();
            this.txtCapacidad.Text = lic.capacidad.ToString();
            this.txtBoxNivelLicuadora.Text = lic.CantNiveles.ToString();
            this.checkBoxPulsador.Checked = false;

        }
        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() == true)
            {
                string nombre = this.txtNombre.Text;

                double precio = double.Parse(this.txtPrecio.Text);

                int potencia = int.Parse(this.txtPotencia.Text);

                double capacidad = double.Parse(this.txtCapacidad.Text);

                this.licuadora = new Licuadora(nombre, precio, potencia, capacidad, int.Parse(txtBoxNivelLicuadora.Text), checkBoxPulsador.Checked);

                base.btnAceptar_Click(sender, e);
                
            }
            
        }




    }
}
