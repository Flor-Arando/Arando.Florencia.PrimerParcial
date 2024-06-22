using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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

            foreach (EtipoComida comida in Enum.GetValues(typeof(EtipoComida)))
            {
                this.cmbBxTipoComida.Items.Add(comida);
            }
            this.cmbBxTipoComida.SelectedItem = EtipoComida.Líquido;
        }

        public FrmMicroondas(Microondas micro) : this ()
        {
            microondas = micro;
            this.txtNombre.Text = micro.Nombre;
            this.txtPrecio.Text = micro.Precio.ToString();
            this.txtPotencia.Text = micro.Potencia.ToString();
            this.txtCapacidad.Text = micro.Capacidad.ToString();
            this.checkBoxPantallaTactil.Checked = micro.PantallaTactil;
            this.checkBoxGrill.Checked = micro.GrillElectrico;          
        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes())
            {               
                this.microondas = new Microondas(this.txtNombre.Text, double.Parse(this.txtPrecio.Text), int.Parse(this.txtPotencia.Text), double.Parse(this.txtCapacidad.Text), this.checkBoxPantallaTactil.Checked, this.checkBoxGrill.Checked);

               
              //  this.microondas.CalcularTiempoCalentamiento(int.Parse(this.txtBxCantGramos.Text), (EtipoComida)this.cmbBxTipoComida.SelectedItem);

               
                base.btnAceptar_Click(sender, e);
            }
            
        }
    }
}
