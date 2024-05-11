using ClassLibraryElectro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Tostadora : Electrodomestico
    {
        public bool tieneRanuras;

        public Tostadora() { }

        public Tostadora(string nombre, double precio, int potencia, double capacidad, int nivel, bool tieneRanuras) : base(nombre, precio, potencia, capacidad, nivel)
        {
            this.tieneRanuras = tieneRanuras;
        }
        public string MostrarTostadora()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar()); // reutilizo código
            sb.AppendLine("Tiene Ranuras:" + this.tieneRanuras);

            return sb.ToString();
        }

        public void Calentar() { } // TODO: definir su ubicación
        public void Descongelar() { } // TODO: definir su ubicación
        public void Tostar() { }
    }
}
