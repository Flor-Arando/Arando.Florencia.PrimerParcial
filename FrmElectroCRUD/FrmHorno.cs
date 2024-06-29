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
            this.txtNombre.Text = h.Nombre;
            this.txtPrecio.Text = h.Precio.ToString();
            this.txtPotencia.Text = h.Potencia.ToString();
            this.txtCapacidad.Text = h.Capacidad.ToString();
            this.GetComboBoxUso().SelectedItem = h.EtipoDeUso;
            this.GetComboBoxConex().SelectedItem = h.EtipoDeConexion;
            this.checkBoxTemporizador.Checked = h.Temporizador;
            this.checkBoxTermostato.Checked = h.Termostato;

           

        }

        protected override void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarTextBoxes())
            {               
                this.horno = new Horno(0,"Horno", this.txtNombre.Text, double.Parse(this.txtPrecio.Text), int.Parse(this.txtPotencia.Text), double.Parse(this.txtCapacidad.Text),
                                        (EtipoDeUso)GetComboBoxUso().SelectedItem, (EtipoDeConexion)GetComboBoxConex().SelectedItem,
                                            this.checkBoxTemporizador.Checked, this.checkBoxTermostato.Checked);
                Debug.WriteLine(this.checkBoxTemporizador.Checked);
                Debug.WriteLine(this.checkBoxTermostato.Checked);
                base.btnAceptar_Click(sender, e);
            }           
        }
    }
}
