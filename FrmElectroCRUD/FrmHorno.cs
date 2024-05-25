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
    public partial class FrmHorno : FrmCocina
    {

        protected Horno horno;
        public Horno Horno
        {
            get { return this.horno; }
        }
        public FrmHorno()
        {
            InitializeComponent();
        }

        public FrmHorno(Horno h) : this()
        {
            horno = h;
            this.txtNombre.Text = h.nombre;
            this.txtPrecio.Text = h.precio.ToString();
            this.txtPotencia.Text = h.potencia.ToString();
            this.txtCapacidad.Text = h.capacidad.ToString();
            this.GetComboBoxUso().SelectedItem = h.EtipoDeUso;
            this.GetComboBoxUso().SelectedItem = h.EtipoDeConexion;
            this.checkBoxTemporizador.Checked = false;
            this.checkBoxLuz.Checked = false;

        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() == true)
            {
                string nombre = this.txtNombre.Text;

                double precio = double.Parse(this.txtPrecio.Text);

                int potencia = int.Parse(this.txtPotencia.Text);

                double capacidad = double.Parse(this.txtCapacidad.Text);

                this.horno = new Horno(nombre, precio, potencia, capacidad, (EtipoDeUso)GetComboBoxConex().SelectedItem,
                                            (EtipoDeConexion)GetComboBoxUso().SelectedItem,
                                            this.checkBoxTemporizador.Checked, this.checkBoxLuz.Checked);

                base.btnAceptar_Click(sender, e);
            }           
        }

        private void FrmHorno_Load(object sender, EventArgs e)
        {

        }
    }
}
