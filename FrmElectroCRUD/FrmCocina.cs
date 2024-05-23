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
using System.Xml.Linq;

namespace FrmElectroCRUD
{
    public partial class FrmCocina : FrmElectrodomestico
    {
     
        protected List<Electrodomestico> electros;

        public List<Electrodomestico> Electros
        {
            get { return this.electros; }
        }
        //+++++++++++++++++++++++++++++++++++++++++++++++++++++

        protected Cocina miCocina;
        public Cocina MiCocina
        {
            get { return this.miCocina; }
        }
        
        public FrmCocina()
        {
            InitializeComponent();
            this.electros = new List<Electrodomestico>();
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

        private void cmbBoxTipoUso_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            Debug.WriteLine($"Soy {this.cmbBoxTipoUso.SelectedItem}");

        }

        private void cmbBoxConexion_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            Debug.WriteLine($"Soy {this.cmbBoxConexion.SelectedItem}");
        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {

            string nombre = this.txtNombre.Text;

            double precio = double.Parse(this.txtPrecio.Text);

            int potencia = int.Parse(this.txtPotencia.Text);

            double capacidad = double.Parse(this.txtCapacidad.Text);

            // recuper info del textbox y luego generar un obj que desp se agrega al listado del formprinc
            this.miCocina = new Cocina(nombre, capacidad, potencia, capacidad, (EtipoDeUso)this.cmbBoxConexion.SelectedItem, (EtipoDeConexion)this.cmbBoxConexion.SelectedItem);
            
            
            base.btnAceptar_Click(sender, e);

          // ((FrmMenu)Owner).listBox2.Items.Add(cocina);
        }
    }
}

