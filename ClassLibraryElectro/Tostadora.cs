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
        public int nivel;

        public Tostadora() { }

        public Tostadora(string nombre, double precio, int potencia, double capacidad, bool tieneRanuras, int nivel) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneRanuras = tieneRanuras;
            this.nivel = nivel;
        }
        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar()); // reutilizo código
            sb.AppendLine("Tiene Ranuras: " + this.tieneRanuras);
            sb.AppendLine("Cantidad De Niveles: " + this.nivel);

            return sb.ToString();
        }

        public void Tostar() { }
    }
}
