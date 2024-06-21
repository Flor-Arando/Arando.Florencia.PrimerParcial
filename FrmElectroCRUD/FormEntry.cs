
using Entidades;
using System.Diagnostics;
using System.Text.Json;

namespace FrmElectroCRUD
{
    /// <summary>
    /// Formulario para iniciar sesión.
    /// </summary>
    public partial class FormEntry : Form
    {
        private string correoIngresado;
        private string claveIngresada;
        private UserLogin user;
        public string CorreoIngresado
        {
            get { return this.correoIngresado; }
            set { this.correoIngresado = value;}    
        }

        public string ClaveIngresada
        {
            get { return this.claveIngresada; }
            set { this.claveIngresada = value;}
        }
        
        public FormEntry()
        {
            InitializeComponent();
        }
        public FormEntry(UserLogin userLogin) : this()
        {
            user = userLogin;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.txtBoxCorreo.Text = user.correo;
            this.textBoxPass.Text = user.clave;
            
        }
        /// <summary>
        /// Ingreso del usuario a la aplicación.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.ClaveIngresada = this.textBoxPass.Text;
            this.CorreoIngresado = this.txtBoxCorreo.Text;
            this.DialogResult = DialogResult.OK;
            AcessoAlUsuario();        
        }
        
        /// <summary>
        /// Validación del usuario mediante la sobrecarga del operador de igualdad para verificar el ingreso a la 
        /// aplicación a través de la deserialización del archivo usuarios.json.  
        /// </summary>
        private void AcessoAlUsuario()
        {
            //FileManager fileManager = new FileManager(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
            FileManager fileManager = new FileManager();
            List<UserLogin> listaUsuario = fileManager.DeserializarJSON();
            UserLogin usuarioIngresado = new UserLogin();
            usuarioIngresado.correo = this.CorreoIngresado;
            usuarioIngresado.clave = this.ClaveIngresada;

            bool esta = false;

            foreach (UserLogin item in listaUsuario)
            {            
                if (item == usuarioIngresado)
                {                                  
                    ActualizarTxt();
                    fileManager.Log(item.apellido, item.nombre, item.legajo, item.correo, item.perfil);
                    FrmMenu formMenu = new FrmMenu(item.nombre, item.perfil);      
                    formMenu.ShowDialog();              
                    esta = true;
                    this.Close();
                    break;
                }               
            }
            if (!esta)
            {
                MessageBox.Show("Ingrese los datos nuevamente!");
                ActualizarTxt();
            }
        }

        /// <summary>
        /// Refresca los campos de texto para que el usuario reingrese nuevamente los datos del ingreso.
        /// </summary>
        public void ActualizarTxt()
        {
            this.txtBoxCorreo.Text = string.Empty;
            this.textBoxPass.Text = string.Empty;
        }    
    }
}
