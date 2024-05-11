using ClassLibraryElectro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Licuadora : Electrodomestico
    {
        public bool tienePulsador;

        public Licuadora() { }

        public Licuadora(string nombre, double precio, int potencia, double capacidad, int nivel, bool tienePulsador) : base(nombre, precio, potencia, capacidad, nivel)
        {
           this.tienePulsador = tienePulsador;
        }

        public string MostrarLicuadora()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar()); // reutiliza el metodo de padre
            sb.AppendLine("Tiene Pulsador:" + this.tienePulsador);
            
            return sb.ToString();
        }

        public void Picar() { }
        public void Licuar() { }
        public void Mezclar() { }
    }
}
