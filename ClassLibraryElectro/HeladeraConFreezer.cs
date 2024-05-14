using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class HeladeraConFreezer : Heladera
    {
        public bool fabricaHielo;
        public HeladeraConFreezer() { }

        public HeladeraConFreezer(string nombre, double precio, int potencia, double capacidad, 
                                    bool tieneDispenserDeAgua, bool luzInterior, bool fabricaHielo) : base(nombre, precio, potencia, capacidad, tieneDispenserDeAgua, luzInterior)
   
        {
            this.fabricaHielo = fabricaHielo;
        }

        public string Congelar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Funcionalidad: Congelar ");
            return sb.ToString();
        }
    }
}
