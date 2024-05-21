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
    public partial class FrmElectrodomestico : Form
    {
        public string nombre;
        public double precio;
        public int potencia;
        public double capacidad;
        public FrmElectrodomestico()
        {
            InitializeComponent();

            this.txtNombre.Text = nombre;
            this.txtPrecio.Text = precio.ToString();
            this.txtPotencia.Text = potencia.ToString();
            this.txtCapacidad.Text = capacidad.ToString();



            //  btnGuardar.Click += new EventHandler(this.btnGuardar_Click);

            Controls.Add(this.txtNombre);
            Controls.Add(this.txtPrecio);
            Controls.Add(this.txtPotencia);
            Controls.Add(this.txtCapacidad);
            Controls.Add(btnGuardar);
        }

     //   public abstract void btnGuardar_Click(object sender, EventArgs e);
        
    }
}
