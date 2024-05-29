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
            LoadLog();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Muestra el visualizador de archivo usaurios.log
        /// </summary>
        private void LoadLog()
        {
            string logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuarios.log.txt");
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
