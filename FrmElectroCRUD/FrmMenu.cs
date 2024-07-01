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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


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

        public AccederDatos accederDatos { get; set; }

        private CancellationTokenSource cancellationTokenSource;

        public FrmMenu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public FrmMenu(string NombreUsuario, string rolUsuario) : this()
        {           
            this.toolStripLabel1.Text = NombreUsuario;
            this.toolStripLabel2.Text = DateTime.Now.ToString("dd/MM/yyyy");

            //prog.multihilo:
            IniciarReloj();
            this.lblHora.Text = "00:00:00";

            this.deposito = new Deposito(2);

            // Suscribirse al evento de CapacidadSuperada
            this.deposito.CapacidadSuperada += Deposito_CapacidadSuperada;
            // Suscribirse al evento de EstaEnDeposito
            this.deposito.EstaEnDeposito += Deposito_EstaEnDeposito;

            this.lblcantMax.Text = this.deposito.capacidad.ToString();
            this.accederDatos = new AccederDatos();
            Actualizar();

            if (rolUsuario == "supervisor")
            {
                this.btnEliminar.Visible = false;
                            
            }
            else if(rolUsuario == "vendedor")
            {
                this.btnCrear.Visible = false;
                this.btnEditar.Visible = false;
                this.btnEliminar.Visible = false;
            }

            CargarVisorFijo();

            // Suscribirse a los eventos
            this.deposito.ElectrodomesticoAgregado += (electrodomestico) =>
            {
                MessageBox.Show($"Se ha agregado: {electrodomestico.Nombre}", "Agregar Electrodoméstico");
            };

            this.deposito.ElectrodomesticoEliminado += (electrodomestico) =>
            {
                MessageBox.Show($"Se ha eliminado: {electrodomestico.Nombre}", "Eliminar Electrodoméstico");
            };

            
        }

        // Manejador del evento EstaEnDeposito
        private void Deposito_EstaEnDeposito(object? sender, EventArgs e)
        {
            MessageBox.Show("¡Campos con valores repetidos!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        // Manejador del evento CapacidadSuperada
        private void Deposito_CapacidadSuperada(object? sender, EventArgs e)
        {           
           MessageBox.Show("Último agregado. ¡Capacidad del depósito superada!", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void CargarVisorFijo()
        {
            List<string> electrodomesticos = new List<string>
            {
            "Cocina",
            "Horno",           
            "Licuadora",
            "Microondas",
            "Tostadora",
            "Heladera sin freezer",
            "Heladera con Freezer"
            };

            foreach (string electrodomestico in electrodomesticos)
            {
                listBox1.Items.Add(electrodomestico);               
            }
        }

       

        string mensaje = "No seleccionó ningún electrodoméstico!";
        string repetido = "Campos con valores repetidos!";

        public void VerificarAlta(Electrodomestico electrodomestico)
        {
            /*
            if (this.deposito == electrodomestico)
            {
                MessageBox.Show(repetido);
            }
            else
            {
                if (this.deposito.electrodomesticos.Count <= deposito.capacidad)
                {
                    this.deposito += electrodomestico;
                    accederDatos.CrearDato(electrodomestico);
                }                
            }*/

            if (this.deposito != electrodomestico) // dispara el evento si esta repetido.
            {

                if (this.deposito.electrodomesticos.Count <= deposito.capacidad)
                {
                    this.deposito += electrodomestico;
                    accederDatos.CrearDato(electrodomestico);                   
                }
            }
        }

        public void VerificarBaja(Electrodomestico electrodomestico)
        {
            /*
            if (this.deposito == electrodomestico) // se comenta por el evento agregado además el -= ya verifica esto dentro de su método para luego eliminarlo.
            {
                this.deposito -= electrodomestico;
                accederDatos.EliminarDato(electrodomestico, electrodomestico.Id);
            }*/           
            this.deposito -= electrodomestico;
            accederDatos.EliminarDato(electrodomestico, electrodomestico.Id);
            
        }

        /*
        public void VerificarModificacion(Electrodomestico electrodomestico)
        {                       
            if (this.deposito == electrodomestico)
            {
                MessageBox.Show(repetido);
            }
            else
            {
                this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = electrodomestico;                              
            }
        }*/

        /// <summary>
        /// Ingresa objetos a la colección mediante la sobrecarga del operador de adición.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCrear_Click(object sender, EventArgs e)
        {
            int indice = this.listBox1.SelectedIndex;

            if (indice != -1)
            {
                if (listBox1.SelectedItem.ToString() == "Heladera con Freezer")
                {
                    FrmHeladeraConFreezer frmHeladeraFreezer = new FrmHeladeraConFreezer();
                    frmHeladeraFreezer.ShowDialog();
                    if (frmHeladeraFreezer.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmHeladeraFreezer.HeladeraConFreezer);
                    }
                }
                else if (listBox1.SelectedItem.ToString() == "Horno")
                {
                    FrmHorno frmHorno = new FrmHorno();
                    frmHorno.ShowDialog();
                    if (frmHorno.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmHorno.Horno);
                    }
                }
                else if (listBox1.SelectedItem.ToString() == "Cocina")
                {
                    FrmCocina frmCocina = new FrmCocina();
                    frmCocina.ShowDialog();
                    if (frmCocina.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmCocina.Cocina);
                    }
                }
                else if (listBox1.SelectedItem.ToString() == "Heladera sin freezer")
                {
                    FrmHeladera frmHeladera = new FrmHeladera();
                    frmHeladera.ShowDialog();
                    if (frmHeladera.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmHeladera.Heladera);
                    }
                }
                else if (listBox1.SelectedItem.ToString() == "Microondas")
                {
                    FrmMicroondas frmMicroondas = new FrmMicroondas();
                    frmMicroondas.ShowDialog();
                    if (frmMicroondas.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmMicroondas.Microondas);
                    }
                }
                else if (listBox1.SelectedItem.ToString() == "Licuadora")
                {
                    FrmLicuadora frmLicuadora = new FrmLicuadora();
                    frmLicuadora.ShowDialog();
                    if (frmLicuadora.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmLicuadora.Licuadora);
                    }
                }
                else if (listBox1.SelectedItem.ToString() == "Tostadora")
                {
                    FrmTostadora frmTostadora = new FrmTostadora();
                    frmTostadora.ShowDialog();
                    if (frmTostadora.DialogResult == DialogResult.OK)
                    {
                        VerificarAlta(frmTostadora.Tostadora);                        
                    }
                }
                Actualizar();
            }
            else
            {
                MessageBox.Show(mensaje);
            }
        }

        /// <summary>
        /// Actualiza el estado de la información del item seleccionado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            int indice = this.listBox2.SelectedIndex; 

            if (indice != -1)
            {
                Electrodomestico item = this.deposito.electrodomesticos[indice];

                if (item is HeladeraConFreezer)
                {                   
                     FrmHeladeraConFreezer frmHeladeraConFreezer = new FrmHeladeraConFreezer((HeladeraConFreezer)this.deposito.electrodomesticos[indice]);
                    
                    if (frmHeladeraConFreezer.ShowDialog() == DialogResult.OK)
                    {
                        /*
                        if (this.deposito == frmHeladeraConFreezer.HeladeraConFreezer)
                        {
                            MessageBox.Show(repetido);
                        }
                        else
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmHeladeraConFreezer.HeladeraConFreezer, item.Id);
                        }*/

                        if (this.deposito != frmHeladeraConFreezer.HeladeraConFreezer)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmHeladeraConFreezer.HeladeraConFreezer, item.Id);
                        }
                    }                   
                }
                else if (item is Horno)
                {
                    
                    FrmHorno frmHorno = new FrmHorno((Horno)this.deposito.electrodomesticos[indice]);

                    if (frmHorno.ShowDialog() == DialogResult.OK)
                    {
                            /*
                         if (this.deposito == frmHorno.Horno) // se comenta por agregar evento personalizado verifica que no este repetido tanto para tabla y archivo
                         {
                             MessageBox.Show(repetido);
                         }
                         else
                         {
                             this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                             accederDatos.ActualizarDato(frmHorno.Horno, item.Id);
                         }*/

                        if (this.deposito != frmHorno.Horno)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmHorno.Horno, item.Id);
                        }
                    }
                }
                else if (item is Cocina)
                {
                    FrmCocina frmCocina = new FrmCocina((Cocina)this.deposito.electrodomesticos[indice]);
                    if (frmCocina.ShowDialog() == DialogResult.OK)
                    {
                        /*
                        if (this.deposito == frmCocina.Cocina)
                        {
                            MessageBox.Show(repetido);
                        }
                        else
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmCocina.Cocina, item.Id);
                        }*/
                        if (this.deposito != frmCocina.Cocina)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmCocina.Cocina, item.Id);
                        }
                    }
                }
                else if (item is Heladera)
                {
                    FrmHeladera frmHeladera = new FrmHeladera((Heladera)this.deposito.electrodomesticos[indice]);
                    if (frmHeladera.ShowDialog() == DialogResult.OK)
                    {
                        /*
                        if (this.deposito == frmHeladera.Heladera)
                        {
                            MessageBox.Show(repetido);
                        }
                        else
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmHeladera.Heladera, item.Id);
                        }*/
                        if (this.deposito != frmHeladera.Heladera)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmHeladera.Heladera, item.Id);
                        }
                    }
                }
                else if (item is Microondas)
                {
                    FrmMicroondas frmMicroondas = new FrmMicroondas((Microondas)this.deposito.electrodomesticos[indice]);
                    if (frmMicroondas.ShowDialog() == DialogResult.OK)
                    {
                        /*
                        if (this.deposito == frmMicroondas.Microondas)
                        {
                            MessageBox.Show(repetido);
                        }
                        else
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmMicroondas.Microondas, item.Id);
                        }*/
                        if (this.deposito != frmMicroondas.Microondas)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmMicroondas.Microondas, item.Id);
                        }                       
                    }
                }
                else if (item is Licuadora)
                {
                    FrmLicuadora frmLicuadora = new FrmLicuadora((Licuadora)this.deposito.electrodomesticos[indice]);
                    if (frmLicuadora.ShowDialog() == DialogResult.OK)
                    {
                        /*
                        if (this.deposito == frmLicuadora.Licuadora)
                        {
                            MessageBox.Show(repetido);
                        }
                        else
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmLicuadora.Licuadora, item.Id);
                        }*/
                        if (this.deposito != frmLicuadora.Licuadora)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmLicuadora.Licuadora, item.Id);
                        }
                    }
                }
                else if (item is Tostadora)
                {
                    FrmTostadora frmTostadora = new FrmTostadora((Tostadora)this.deposito.electrodomesticos[indice]);
                    if (frmTostadora.ShowDialog() == DialogResult.OK)
                    {
                        /*
                        if (this.deposito == frmTostadora.Tostadora)
                        {
                            MessageBox.Show(repetido);
                        }
                        else
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmTostadora.Tostadora, item.Id);
                        }*/
                        if (this.deposito != frmTostadora.Tostadora)
                        {
                            this.deposito.electrodomesticos[this.listBox2.SelectedIndex] = item;
                            accederDatos.ActualizarDato(frmTostadora.Tostadora, item.Id);
                        }
                    }
                }
                Actualizar();
            }
            else
            {
                MessageBox.Show($"{mensaje}");
            }
        }

        /// <summary>
        /// Elimina los objetos de la colección mediante la sobrecarga del operador de sustracción(-).
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice = this.listBox2.SelectedIndex;          

            if (indice != -1)
            {
                DialogResult result = MessageBox.Show("¿Desea eliminar?", "Eliminar producto", MessageBoxButtons.OKCancel);

                if (result == DialogResult.OK)
                {
                    Electrodomestico item = this.deposito.electrodomesticos[indice];

                    if (item is HeladeraConFreezer)
                    {
                        VerificarBaja((HeladeraConFreezer)item);
                    }
                    else if (item is Horno)
                    {
                        VerificarBaja((Horno)item);                      
                    }
                    else if (item is Cocina)
                    {
                        VerificarBaja((Cocina)item);
                    }
                    else if (item is Heladera)
                    {
                        VerificarBaja((Heladera)item);
                    }
                    else if (item is Microondas)
                    {
                        VerificarBaja((Microondas)item);
                    }
                    else if (item is Licuadora)
                    {
                        VerificarBaja((Licuadora)item);
                    }
                    else if (item is Tostadora)
                    {   
                        VerificarBaja((Tostadora)item);
                    }
                    Actualizar();
                }
            }
            else
            {
                MessageBox.Show(this.mensaje);
            }
        }

        /// <summary>
        /// Actualiza los items que contiene la lista de electrodomésticos en el visor principal.
        /// </summary>
        public void Actualizar()
        {
            /*
            foreach (Electrodomestico item in this.deposito.electrodomesticos)
            {
                this.listBox2.Items.Add($"{item.Nombre} - {item.Precio} $ - {item.Potencia} Watts - {item.Capacidad}Lts");
            }*/

            this.deposito.electrodomesticos = accederDatos.ObtenerTodosLosElectrodomesticos();
            this.listBox2.Items.Clear();

            foreach (Electrodomestico item in this.deposito.electrodomesticos)
            {               
                this.listBox2.Items.Add($"id:{item.Id} -{item.Nombre} - {item.Precio} $ - {item.Potencia} Watts - {item.Capacidad}Lts");                
            }
            this.lblCantidad.Text = this.deposito.electrodomesticos.Count.ToString();
        }

        /// <summary>
        /// Muestra la infomación completa de cada electrodoméstico que se haya seleccionado del visor principal.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDetalle_Click(object sender, EventArgs e)
        {
            if (this.listBox2.SelectedIndex != -1)
            {
                Electrodomestico electro = (Electrodomestico)this.deposito.electrodomesticos[this.listBox2.SelectedIndex];              

                FrmDetalles frmDetalles = new FrmDetalles(electro + electro.Funcionalidad() + electro.Descripcion() + electro.ModoEncendido() + electro.ModoApagado(), 
                                                            ((string)electro)); // método explicito               

                frmDetalles.ShowDialog();
            }
            else
            {
                MessageBox.Show($"{mensaje}");
            }
        }

        /// <summary>
        /// Método que posibilita al usuario elegir la ubicación para buscar y abrir el archivo deserializado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.Title = "Abrir archivo XML";
            this.openFileDialog1.Filter = "XML files|*.xml";
            this.openFileDialog1.DefaultExt = "xml";

            DialogResult rta = this.openFileDialog1.ShowDialog();

            if (rta == DialogResult.OK)
            {
                try
                {
                    FileManager fileManager = new FileManager(this.openFileDialog1.FileName);

                    MessageBox.Show($"{this.openFileDialog1.FileName}");

                    this.deposito.electrodomesticos = fileManager.DeserializarListaXML<Electrodomestico>();
                    // para traer el archivo es necesario cargarlo a la lista deposito, además la app funciona con la base de datos.
                    // si el ID del electro del archivo también esta en la base de datos, no se carga, sino existe ese ID lo agrega y muestra.
                    foreach (Electrodomestico item in this.deposito.electrodomesticos)
                    {
                        accederDatos.CrearDato(item);
                    }
                    Actualizar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al cargar el archivo: {ex.Message}");
                }              
            }
        }

        /// <summary>
        /// Método que posibilita al usuario elegir la ubicación para guardar el archivo serializado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void guardarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.saveFileDialog1.Title = "Guardar archivo XML";
            this.saveFileDialog1.Filter = "XML files|*.xml";
            this.saveFileDialog1.DefaultExt = "xml";

            DialogResult rta = this.saveFileDialog1.ShowDialog();

            if (rta == DialogResult.OK)
            {
                try
                {
                    FileManager fileManager = new FileManager(this.saveFileDialog1.FileName);
                    MessageBox.Show($"{this.saveFileDialog1.FileName}");
                    fileManager.SerializarListaXML(this.deposito.electrodomesticos);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al guardar el archivo: {ex.Message}");
                }                
            }
        }
        /// <summary>
        /// Es un evento del formulario que le da la posibilidad al usuario cancelar el cierre de la aplicación.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                cancellationTokenSource.Cancel(); // se cancela la tarea del reloj.
            }
            else
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// Muestra la informaciín del usuario que accedió a la aplicación.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLog frmLog = new FrmLog();
            frmLog.ShowDialog();
        }
        /// <summary>
        /// Método para ordenar la lista por precio de menor a mayor o viceversa de los productos cargados. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.deposito.OrdenarPorPrecio(true);
            Actualizar();
        }

        private void mayorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.deposito.OrdenarPorPrecio(false);
            Actualizar();
        }

        /// <summary>
        /// Método para ordenar por nombre la lista de productos cargados en forma ascendente o descendente. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ascendenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Debug.WriteLine($"desde forms: {this.deposito.OrdenarPorNombre(false)}");
            this.deposito.OrdenarPorNombre(true);
            Actualizar();
        }

        private void descendenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // Debug.WriteLine($"desde forms: {this.deposito.OrdenarPorNombre(false)}");
             this.deposito.OrdenarPorNombre(false);

        }

        private void IniciarReloj()
        {
            cancellationTokenSource = new CancellationTokenSource();
            CancellationToken token = cancellationTokenSource.Token;

            Task.Run(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    ActualizarReloj();
                    Thread.Sleep(1000); // Espera 1 segundo antes de actualizar nuevamente
                }
            }, token);
        }

        private void ActualizarReloj()
        {
            if (lblHora.InvokeRequired)
            {
                lblHora.Invoke(new Action(() =>
                {
                    lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
                }));
            }
            else
            {
                lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
            }
        }
    }

}
