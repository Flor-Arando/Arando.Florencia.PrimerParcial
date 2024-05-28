using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;


namespace FrmElectroCRUD
{
    public partial class FrmMenu : Form
    {

        protected Deposito deposito;
        public Deposito Deposito
        {
            get { return deposito; }
            set { deposito = value; }
        }

        public ListBox GetListBoxAgregados()
        {
            return this.listBox2;
        }
        public FrmMenu(string valor)
        {
            InitializeComponent();
            this.toolStripLabel1.Text = valor;
            this.toolStripLabel2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            this.StartPosition = FormStartPosition.CenterScreen;
            this.deposito = new Deposito(3);
        }

        string mensaje = "No seleccionó ningún producto";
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
                            this.deposito += frmCocina.Cocina;
                            Actualizar();
                            MessageBox.Show($"{this.deposito.Mostrar()}");
                            /*
                            if(this.deposito.electrodomesticos.Contains(frmCocina.Cocina))
                            {
                                // un msjito de repetido. si usa auto ya estaria , y sino recorrer. metodo en deposito q haga eso.
                                MessageBox.Show("Repetido");
                            }*/
                        }
                        break;

                    case "Horno":
                        FrmHorno frmHorno = new FrmHorno();
                        frmHorno.ShowDialog();
                        if (frmHorno.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmHorno.Horno;
                            Actualizar();
                            MessageBox.Show($"{this.deposito.Mostrar()}");
                        }
                        break;

                    case "Heladera sin Freezer":
                        FrmHeladera frmHeladera = new FrmHeladera();
                        frmHeladera.ShowDialog();
                        if (frmHeladera.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmHeladera.Heladera;
                            Actualizar();
                        }
                        break;

                    case "Heladera con Freezer":
                        FrmHeladeraConFreezer frmHeladeraFreezer = new FrmHeladeraConFreezer();
                        frmHeladeraFreezer.ShowDialog();
                        if (frmHeladeraFreezer.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmHeladeraFreezer.HeladeraConFreezer;
                            Actualizar(); // lo muestra
                        }
                        break;

                    case "Licuadora":
                        FrmLicuadora frmLicuadora = new FrmLicuadora();
                        frmLicuadora.ShowDialog();
                        if (frmLicuadora.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmLicuadora.Licuadora;
                            Actualizar();
                        }
                        break;

                    case "Microondas":
                        FrmMicroondas frmMicroondas = new FrmMicroondas();
                        frmMicroondas.ShowDialog();
                        if (frmMicroondas.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmMicroondas.Microondas;
                            Actualizar();
                        }
                        break;

                    case "Tostadora":
                        FrmTostadora frmTostadora = new FrmTostadora();
                        frmTostadora.ShowDialog();
                        if (frmTostadora.DialogResult == DialogResult.OK)
                        {
                            this.deposito += frmTostadora.Tostadora;
                            Actualizar();
                        }
                        break;
                }
            }
            else
            {
                MessageBox.Show($"{mensaje}");
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int indice = this.listBox2.SelectedIndex;

            if (indice != -1)
            {
                switch (this.listBox2.SelectedItem)
                {
                    case HeladeraConFreezer:
                        FrmHeladeraConFreezer frmHeladeraConFreezer = new FrmHeladeraConFreezer((HeladeraConFreezer)this.deposito.Electrodomesticos[indice]);
                        frmHeladeraConFreezer.ShowDialog();
                        if (frmHeladeraConFreezer.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.electrodomesticos[indice] = frmHeladeraConFreezer.HeladeraConFreezer;
                            Actualizar();
                        }
                        break;

                    case Horno:
                        FrmHorno frmHorno = new FrmHorno((Horno)this.deposito.Electrodomesticos[indice]);
                        frmHorno.ShowDialog();
                        if (frmHorno.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.electrodomesticos[indice] = frmHorno.Horno;
                            Actualizar();
                        }
                        break;

                    case Cocina:
                        FrmCocina frmCocina = new FrmCocina((Cocina)this.deposito.Electrodomesticos[indice]);
                        frmCocina.ShowDialog();
                        if (frmCocina.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.electrodomesticos[indice] = frmCocina.Cocina;
                            Actualizar();
                        }
                        break;

                    case Heladera:
                        FrmHeladera frmHeladera = new FrmHeladera((Heladera)this.deposito.Electrodomesticos[indice]);
                        frmHeladera.ShowDialog();
                        if (frmHeladera.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.electrodomesticos[indice] = frmHeladera.Heladera;
                            Actualizar();
                        }
                        break;

                    case Microondas:
                        FrmMicroondas frmMicroondas = new FrmMicroondas((Microondas)this.deposito.Electrodomesticos[indice]);
                        frmMicroondas.ShowDialog();
                        if (frmMicroondas.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.electrodomesticos[indice] = frmMicroondas.Microondas;
                            Actualizar();
                        }
                        break;

                    case Licuadora:
                        FrmLicuadora frmLicuadora = new FrmLicuadora((Licuadora)this.deposito.Electrodomesticos[indice]);
                        frmLicuadora.ShowDialog();
                        if (frmLicuadora.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.electrodomesticos[indice] = frmLicuadora.Licuadora;
                            Actualizar();
                        }
                        break;

                    case Tostadora:
                        FrmTostadora frmTostadora = new FrmTostadora((Tostadora)this.deposito.Electrodomesticos[indice]);
                        frmTostadora.ShowDialog();
                        if (frmTostadora.ShowDialog() == DialogResult.OK)
                        {
                            this.deposito.Electrodomesticos[indice] = frmTostadora.Tostadora;
                            Actualizar();
                        }
                        break;
                }
            }
            else
            {
                MessageBox.Show($"{mensaje}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice = this.listBox2.SelectedIndex;

            if (indice != -1)
            {
                DialogResult result = MessageBox.Show("¿Desea eliminar?", "Eliminar producto", MessageBoxButtons.OKCancel);

                switch (this.listBox2.SelectedItem)
                {
                    case HeladeraConFreezer:
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (HeladeraConFreezer)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;

                    case Horno:                       
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (Horno)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;
                    case Cocina:
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (Cocina)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;

                    case Heladera:
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (Heladera)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;

                    case Microondas:
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (Microondas)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;

                    case Licuadora:
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (Licuadora)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;

                    case Tostadora:
                        if (result == DialogResult.OK)
                        {
                            this.deposito -= (Tostadora)this.deposito.Electrodomesticos[indice];
                            Actualizar();
                        }
                        break;
                }
            }
        }

        public void Actualizar()
        {
            this.listBox2.Items.Clear();

            foreach (Electrodomestico item in this.deposito.Electrodomesticos)
            {
                this.listBox2.Items.Add(item);
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            if (this.listBox2.SelectedIndex != -1)
            {
                Electrodomestico electro = (Electrodomestico)this.listBox2.SelectedItem;
                FrmDetalles frmDetalles = new FrmDetalles(electro.Operar() + electro.Mostrar() + electro);
                frmDetalles.ShowDialog();
            }
            else
            {
                MessageBox.Show($"{mensaje}");
            }
        }
        /// <summary>
        /// Método para ordenar por nombre la lista de productos cargados en forma ascendente. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void nombreAZToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.deposito.OrdenarPorNombreAsc(this.deposito.Electrodomesticos);
            Actualizar();

        }

        /// <summary>
        /// Método para ordenar por nombre la lista de productos cargados en forma descendente. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void nombreZAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.deposito.OrdenarPorNombreDesc(this.deposito.Electrodomesticos);
            Actualizar();
        }

        /// <summary>
        /// Método para ordenar la lista por precio de menor a mayor de los productos cargados. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menorPrecioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.deposito.OrdenarPorMenorPrecio(this.deposito.Electrodomesticos);
            Actualizar();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.Title = "Abrir archivo XML";
            this.openFileDialog1.Filter = "XML files|*.xml|TXT files|*.txt";
            this.openFileDialog1.DefaultExt = "xml";
            this.openFileDialog1.FileName = "electros";

            DialogResult rta = this.openFileDialog1.ShowDialog();

            if (rta == DialogResult.OK)
            {
                FileManager fileManager = new FileManager();
                this.deposito.Electrodomesticos = fileManager.LeerLista();
                Actualizar();
            }
        }

        private void guardarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.saveFileDialog1.Title = "Guardar archivo XML";
            this.saveFileDialog1.Filter = "XML files|*.xml|TXT files|*.txt";
            this.saveFileDialog1.DefaultExt = "xml";
            // this.saveFileDialog1.CheckPathExists = true;
            // this.saveFileDialog1.CheckFileExists = false;

            DialogResult rta = this.saveFileDialog1.ShowDialog();

            if (rta == DialogResult.OK)
            {
                FileManager fileManager = new FileManager();
                fileManager.EscribirLista(this.deposito.Electrodomesticos);
            }
        }
        /// <summary>
        /// Es un evento del formulario que le da la posibilidad al usuario cancelar el cierre de la aplicación.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea salir?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLog frmLog = new FrmLog();
            frmLog.ShowDialog();

        }
    }

}
