//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Microondas : Electrodomestico
    {
        public bool tieneLuzInterior { get; set; }
        public bool grillElectrico { get; set; }

        public bool TieneLuzInterior
        {
            get { return this.tieneLuzInterior; }
            set { this.tieneLuzInterior = value;}
        }

        public bool GrillElectrico
        {
            get { return this.grillElectrico; }
            set { this.grillElectrico = value;}
        }
   
        public Microondas() { }

        public Microondas(string nombre, double precio, int potencia, double capacidad, bool tieneLuzInterior, bool grillElectrico) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneLuzInterior = tieneLuzInterior;
            this.grillElectrico = grillElectrico;
        }



        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Tiene Luz Interior:" + this.tieneLuzInterior);
            sb.AppendLine("Tiene Grill Electrico:" + this.grillElectrico);

            return sb.ToString();
        }

        public void Calentar() { } // TODO: definir su ubicación
        public void Descongelar() { } // TODO: definir su ubicación

    }
}
