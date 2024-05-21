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
    public partial class FrmTostadora : FrmElectrodomestico
    {
        private bool tieneRanuras;
        private int cantNiveles;

        public FrmTostadora()
        {
            InitializeComponent();
        }
    }
}
