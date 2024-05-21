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
    public partial class FrmMicroondas : FrmElectrodomestico
    {
        private bool tieneLuzInterior;
        private bool grillElectrico;
        public FrmMicroondas()
        {
            InitializeComponent();
        }
    }
}
