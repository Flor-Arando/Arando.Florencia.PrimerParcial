using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmElectroCRUD
{
    public partial class FrmMenu : Form
    {
        protected Deposito deposito;
        public FrmMenu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.deposito = new Deposito(10);
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                switch (listBox1.SelectedItem)
                {
                    case "Cocina":
                        FrmCocina frmCocina = new FrmCocina();
                        frmCocina.ShowDialog();
                        if (frmCocina.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmCocina.MiCocina; // lo agregra ok

                            this.listBox2.Items.Add(frmCocina.MiCocina.ToString());
                            MessageBox.Show($"{this.deposito.Mostrar()}");

                        }
                        break;

                    case "Horno":
                        FrmHorno frmHorno = new FrmHorno();
                        frmHorno.ShowDialog();
                        break;

                    case "Heladera sin Freezer":
                        FrmHeladera frmHeladera = new FrmHeladera();
                        frmHeladera.ShowDialog();
                        break;

                    case "Heladera con Freezer":
                        FrmHeladeraConFreezer frmHeladeraFreezer = new FrmHeladeraConFreezer();
                        frmHeladeraFreezer.ShowDialog();
                        break;

                    case "Licuadora":
                        FrmLicuadora frmLicuadora = new FrmLicuadora();
                        frmLicuadora.ShowDialog();

                        break;

                    case "Microondas":
                        FrmMicroondas frmMicroondas = new FrmMicroondas();
                        frmMicroondas.ShowDialog();
                        break;

                    case "Tostadora":
                        FrmTostadora frmTostadora = new FrmTostadora();
                        frmTostadora.ShowDialog();
                        break;
                }
            }
            else
            {
                MessageBox.Show("No seleccionó ningún producto ");
            }

        }



        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int itemSeleccionado = this.listBox2.SelectedIndex;
            if (itemSeleccionado != -1)
            {
                DialogResult result = MessageBox.Show("Desea eliminar?", "Eliminar producto", MessageBoxButtons.OKCancel);

                if (result == DialogResult.OK)
                {
                    this.deposito.electrodomesticos.RemoveAt(itemSeleccionado);
                   // this.deposito -= frmCocina.MiCocina;
                    //ActualizarVisor();
                    this.listBox2.Items.Clear();

                    foreach(Electrodomestico c in this.deposito.Electrodomesticos)
                    {
                        this.listBox2.Items.Add(c);
                        MessageBox.Show($"{this.deposito.Mostrar()}");
                    }
                }
            }
            else
            {
                MessageBox.Show("No seleccionó ningún producto para eliminar");
            }
        }
    }

}
