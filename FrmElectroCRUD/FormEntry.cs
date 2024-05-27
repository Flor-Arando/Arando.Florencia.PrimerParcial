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
        public string apellido;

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
                    ActualizarTxt();
                    fileManager.Log(item.apellido, item.nombre, item.legajo, item.correo, item.perfil);
                    FrmMenu formMenu = new FrmMenu(item.nombre);                    
                    formMenu.ShowDialog();                    
                    esta = true;                   
                    break;
                }               
            }
            if (!esta)
            {
                MessageBox.Show("Ingrese los datos nuevamente!");
                ActualizarTxt();
            }
        }

        public void ActualizarTxt()
        {
            this.txtBoxCorreo.Text = string.Empty;
            this.textBoxPass.Text = string.Empty;
        }
     
    }
}
