using ClassLibraryElectro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Microondas : Electrodomestico
    {
        public bool tieneLuzInterior;
        public bool grillElectrico;

        public Microondas() { }

        public Microondas(string nombre, double precio, int potencia, double capacidad, bool tieneLuzInterior, bool grillElectrico) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneLuzInterior = tieneLuzInterior;
            this.grillElectrico = grillElectrico;
        }

        public string MostrarMicroondas()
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
