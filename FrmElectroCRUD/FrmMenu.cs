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
        public FrmMenu()
        {
            InitializeComponent();

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                switch (listBox1.SelectedItem)
                {
                    case "Cocina":
                        FrmCocina frmCocina = new FrmCocina();
                        frmCocina.Show();
                        break;

                    case "Horno":
                        FrmHorno frmHorno = new FrmHorno();
                        frmHorno.Show();
                        break;

                    case "Heladera sin Freezer":
                        FrmHeladera frmHeladera = new FrmHeladera();
                        frmHeladera.Show();
                        break;

                    case "Heladera con Freezer":
                        FrmHeladeraConFreezer frmHeladeraFreezer = new FrmHeladeraConFreezer();
                        frmHeladeraFreezer.Show();
                        break;

                    case "Licuadora":
                        FrmLicuadora frmLicuadora = new FrmLicuadora();
                        frmLicuadora.Show();

                        break;

                    case "Microondas":
                        FrmMicroondas frmMicroondas = new FrmMicroondas();
                        frmMicroondas.Show();
                        break;

                    case "Tostadora":
                        FrmTostadora frmTostadora = new FrmTostadora();
                        frmTostadora.Show();
                        break;
                }
            }
            else
            {
                MessageBox.Show("No seleccionó ningún producto ");
            }
           
            /* Abrir un formulario secundario
            FrmElectrodomestico frmAgregar = new FrmElectrodomestico();
            frmAgregar.Show();*/

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }
    }
}
