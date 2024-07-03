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
    public partial class FrmLog : Form
    {
        public FrmLog()
        {
            InitializeComponent();
            CargarLog();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Muestra en el visor el log de usaurios
        /// </summary>
        private void CargarLog()
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "usuariosE.log.txt");
            if (File.Exists(logPath))
            {
                string logContent = File.ReadAllText(logPath);
                this.richTextBoxUsuario.Text = logContent;
            }
            else
            {
                this.richTextBoxUsuario.Text = "No hay registros disponibles.";
            }
        }
    }
}
