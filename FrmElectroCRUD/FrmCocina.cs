using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace FrmElectroCRUD
{
    public partial class FrmCocina : FrmElectrodomestico
    {

        protected Cocina cocina;
        public Cocina Cocina
        {
            get { return this.cocina; }
        }
        
        public ComboBox GetComboBoxConex()
        {
            return this.cmbBoxConexion;
        }

        public ComboBox GetComboBoxUso()
        {
            return this.cmbBoxTipoUso;
        }

        public FrmCocina()
        {
            InitializeComponent();
            foreach (EtipoDeConexion conexion in Enum.GetValues(typeof(EtipoDeConexion)))
            {
                this.cmbBoxConexion.Items.Add(conexion);
            }
            this.cmbBoxConexion.SelectedItem = EtipoDeConexion.Gas; // se selecciona x default

            foreach (EtipoDeUso uso in Enum.GetValues(typeof(EtipoDeUso)))
            {
                this.cmbBoxTipoUso.Items.Add(uso);
            }
            this.cmbBoxTipoUso.SelectedItem = EtipoDeUso.Doméstico;
        }

        public FrmCocina(Cocina c) : this()
        {
            cocina = c;
            this.txtNombre.Text = c.nombre;
            this.txtPrecio.Text = c.precio.ToString();
            this.txtPotencia.Text = c.potencia.ToString();
            this.txtCapacidad.Text = c.capacidad.ToString();
            this.cmbBoxTipoUso.SelectedItem = c.EtipoDeUso;
            this.cmbBoxConexion.SelectedItem = c.EtipoDeConexion;
        }

        //Si EsValido devuelve false, mostrar el MessageBox
        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes() == true)
            {
                string nombre = this.txtNombre.Text;

                double precio = double.Parse(this.txtPrecio.Text);

                int potencia = int.Parse(this.txtPotencia.Text);

                double capacidad = double.Parse(this.txtCapacidad.Text);

                this.cocina = new Cocina(nombre, precio, potencia, capacidad, (EtipoDeUso)this.cmbBoxConexion.SelectedItem,
                                            (EtipoDeConexion)this.cmbBoxConexion.SelectedItem);

                base.btnAceptar_Click(sender, e);              
            }
          // ((FrmMenu)Owner).listBox2.Items.Add(cocina);
        }

       
       



}
}

