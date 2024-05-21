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
    public partial class FrmLicuadora : FrmElectrodomestico
    {
        private bool tienePulsador; // { get; set; }
        private int CantNiveles; // { get; set; }

        public FrmLicuadora()
        {
            InitializeComponent();
        }

       
    }
}
