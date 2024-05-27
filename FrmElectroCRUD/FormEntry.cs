//using ClassLibraryElectro;
using Entidades;
using System.Diagnostics;
using System.Text.Json;

namespace FrmElectroCRUD
{
    public partial class FormEntry : Form
    {
        public string correoIngresado;
        public string claveIngresada;

        private string nombreUsuarioI;
        public string NombreUsuarioI
        {
            get { return this.nombreUsuarioI; }
            set { this.nombreUsuarioI = value;}
        }

        private UserLogin user;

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
        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.claveIngresada = this.textBoxPass.Text;
            this.correoIngresado = this.txtBoxCorreo.Text;
            this.DialogResult = DialogResult.OK;
            AcessoAlUsuario();
        }

        
        private void AcessoAlUsuario()
        {
            FileManager fileManager = new FileManager();
            List<UserLogin> listaUsuario = fileManager.DeserializarJSON();
            UserLogin usuarioIngresado = new UserLogin();
            usuarioIngresado.correo = this.correoIngresado;
            usuarioIngresado.clave = this.claveIngresada;          

            bool esta = false;

            foreach (UserLogin item in listaUsuario)
            {
                if (item == usuarioIngresado)
                {
                    string nombreUsuario = item.nombre;
                   // MessageBox.Show($"Hola {nombreUsuario}");
                    FrmMenu formMenu = new FrmMenu(nombreUsuario);
                    formMenu.StartPosition = FormStartPosition.CenterScreen;
                    formMenu.ShowDialog();
                    esta = true;
                    
                    break;
                }                        
            }
            if (!esta)
            {
                MessageBox.Show("Ingrese los datos nuevamente!");
            }
            Close();

        }

    
       
    }
}
