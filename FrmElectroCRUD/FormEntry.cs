using ClassLibraryElectro;
using System.Diagnostics;
using System.Text.Json;

namespace FrmElectroCRUD
{
    public partial class FormEntry : Form
    {
        public string correoIngresado;
        public string claveIngresada;
        private UserLogin user;

        public FormEntry()
        {
            InitializeComponent();
        }
        public FormEntry(UserLogin userLogin): this()
        {                
            user = userLogin;
            this.txtBoxCorreo.Text = user.correo;
            this.textBoxPass.Text = user.clave;

            this.StartPosition = FormStartPosition.CenterScreen;
            //this.btnLogin.Click -= new EventHandler(this.btnLogin_Click);

            // Define the border style of the form to a dialog box.
            // this.FormBorderStyle = FormBorderStyle.FixedDialog;

            //this.MaximizeBox = false;
            // Set the MinimizeBox to false to remove the minimize box.
            //this.MinimizeBox = false;

            // labelEmail.Text = UserLogin.email.ToString(); ?
        }
        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            AcessoAlUsuario();
            
        }
        private void txtBoxCorreo_TextChanged(object sender, EventArgs e)
        {
            this.correoIngresado = this.txtBoxCorreo.Text;
        }

        private void AcessoAlUsuario()
        {
            
            FileManager fileManager = new FileManager();

            List<UserLogin> listUser = fileManager.DeserializarJSON();

            foreach (UserLogin item in listUser)
            {
                if ((item.clave == this.claveIngresada) && (item.correo == this.correoIngresado))
                {
                    Debug.WriteLine($"{item.clave} es igual a {this.claveIngresada}");
                    Debug.WriteLine($"{item.correo} es igual a {this.correoIngresado}");
                    MessageBox.Show("Bienvenido");
                    FormMenu formMenu = new FormMenu();
                    formMenu.StartPosition = FormStartPosition.CenterScreen;
                    formMenu.ShowDialog();


                }               
            }
        }
        private void textBoxPass_TextChanged(object sender, EventArgs e)
        {
            this.claveIngresada = this.textBoxPass.Text;
        }
    }
}
