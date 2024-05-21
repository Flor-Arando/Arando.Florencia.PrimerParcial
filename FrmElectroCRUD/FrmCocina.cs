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
    public partial class FrmCocina : FrmElectrodomestico
    {
        private EtipoDeUso etipoDeUso;
        private EtipoDeConexion etipoDeConexion;

        public FrmCocina()
        {
            InitializeComponent();

            //  ComboBox con los valores del enumerado
            // this.cmbBoxTipoUso.Items.GetEnumerator() = etipoDeUso;
            this.cmbBoxTipoUso.DataSource = Enum.GetValues(typeof(EtipoDeUso));
            this.cmbBoxConexion.DataSource = Enum.GetValues(typeof(EtipoDeConexion));

            // Suscribir al evento SelectedIndexChanged del ComboBox
            cmbBoxTipoUso.SelectedIndexChanged += cmbBoxTipoUso_SelectedIndexChanged;
            cmbBoxConexion.SelectedIndexChanged += cmbBoxConexion_SelectedIndexChanged;
        }


        private void cmbBoxTipoUso_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Capturar el valor seleccionado y guardarlo en el atributo
            this.etipoDeUso = (EtipoDeUso)cmbBoxTipoUso.SelectedItem;

        }

        private void cmbBoxConexion_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.etipoDeConexion = (EtipoDeConexion)cmbBoxConexion.SelectedItem;
        }

        /*  protected override void btnGuardar_Click(object sender, EventArgs e)
          {

         }*/
    }
}

