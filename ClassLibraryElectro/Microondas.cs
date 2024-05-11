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

        public Microondas() { }

        public Microondas(string nombre, double precio, int potencia, double capacidad, bool tieneLuzInterior) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneLuzInterior = tieneLuzInterior;
        }

        public void Calentar() { } // TODO: definir su ubicación
        public void Descongelar() { } // TODO: definir su ubicación
        public void Cocinar() { }

    }
}
