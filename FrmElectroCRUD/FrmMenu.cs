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
using static System.ComponentModel.Design.ObjectSelectorEditor;


namespace FrmElectroCRUD
{
    public partial class FrmMenu : Form
    {
        protected Deposito deposito;


        //*+++++++++++++++++++++++++++++++++++++++++

        public Deposito Deposito
        {
            get { return deposito; }
            set { deposito = value; }
        }

        protected List<Electrodomestico> electros;

        public List<Electrodomestico> Electros
        {
            get { return this.electros; }
        }
        public FrmMenu()
        {
            InitializeComponent();
            this.electros = new List<Electrodomestico>();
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
                            this.deposito.Electrodomesticos.Add(frmCocina.Cocina); // lo agregra ok pero si esta repetido lo agrega igual
                            this.deposito += frmCocina.Cocina; 
                            Actualizar();
                            //this.listBox2.Items.Add(frmCocina.MiCocina.ToString());
                            MessageBox.Show($"{this.deposito.Mostrar()}");
                        }
                        break;

                    case "Horno":
                        FrmHorno frmHorno = new FrmHorno();
                        frmHorno.ShowDialog();
                        if(frmHorno.DialogResult == DialogResult.OK)
                        {                            
                            this.deposito += frmHorno.Horno;
                            //this.deposito.Electrodomesticos.Add(frmHorno.Horno);
                            Actualizar();
                            //this.listBox2.Items.Add(frmCocina.MiCocina.ToString());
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
                MessageBox.Show("No seleccionó ningún producto ");
            }

        }



        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int i = this.listBox2.SelectedIndex;
            /*
            if (i != -1)
            {
                FrmCocina frmCocina = new FrmCocina((Cocina)this.deposito.Electrodomesticos[i]);
                frmCocina.ShowDialog();
                if(frmCocina.ShowDialog() == DialogResult.OK)
                {
                    this.deposito.electrodomesticos[i] = frmCocina.Cocina;
                    this.listBox2.Items.Clear();
                    foreach (Cocina c in this.deposito.Electrodomesticos)
                    {
                        this.listBox2.Items.Add(c);
                    }
                }

            }*/
            
            if (i != -1)
            {
                FrmHorno frmHorno = new FrmHorno((Horno)this.deposito.Electrodomesticos[i]);
                frmHorno.ShowDialog();
                if (frmHorno.ShowDialog() == DialogResult.OK)
                {
                    this.deposito.electrodomesticos[i] = frmHorno.Horno;
                    this.listBox2.Items.Clear();
                    foreach (Horno h in this.deposito.Electrodomesticos)
                    {
                        this.listBox2.Items.Add(h);
                    }
                }

            }
            else
            {
                MessageBox.Show("..");
            }
            /*
            if (i != -1)
            {
                FrmHeladera frmHeladera= new FrmHeladera((Heladera)this.deposito.Electrodomesticos[i]);
                frmHeladera.ShowDialog();
                if (frmHeladera.ShowDialog() == DialogResult.OK)
                {
                    this.deposito.electrodomesticos[i] = frmHeladera.Heladera;
                    this.listBox2.Items.Clear();
                    foreach (Heladera heladera in this.deposito.Electrodomesticos)
                    {
                        this.listBox2.Items.Add(heladera);
                       // MessageBox.Show($"editado: {this.deposito.Mostrar()}");
                        MessageBox.Show($"editado: {frmHeladera.Heladera.Operar()}");
                    }
                }

            }
            else
            {
                MessageBox.Show("..");
            }*/
          
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int itemSeleccionado = this.listBox2.SelectedIndex;
            if (itemSeleccionado != -1)
            {
                DialogResult result = MessageBox.Show("¿Desea eliminar?", "Eliminar producto", MessageBoxButtons.OKCancel);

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

        public void Actualizar()
        {
            this.listBox2.Items.Clear();
           /* foreach (Electrodomestico electro in this.electros)
            {
                this.listBox2.Items.Add(electro);
            }*/

            foreach (Electrodomestico item in this.deposito.Electrodomesticos)
            {
                this.listBox2.Items.Add(item);
            }
        }
    }

}
