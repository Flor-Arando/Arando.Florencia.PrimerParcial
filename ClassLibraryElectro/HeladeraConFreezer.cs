using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class HeladeraConFreezer : Heladera
    {
        private bool fabricaHielo { get; set; }
        public bool FabricaHielo
        {
            get { return this.fabricaHielo;}
            set { this.fabricaHielo = value;}
        }
        public HeladeraConFreezer() { }

        public HeladeraConFreezer(string nombre, double precio, int potencia, double capacidad, 
                                    bool tieneDispenserDeAgua, bool luzInterior, bool fabricaHielo) : base(nombre, precio, potencia, capacidad, tieneDispenserDeAgua, luzInterior)
   
        {
            this.fabricaHielo = fabricaHielo;
        }


        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.Mostrar());
            
            if (this.fabricaHielo)
            {
                sb.AppendLine("Fabrica hielo: SI");
            }
            else
            {
                sb.AppendLine("Fabrica hielo: NO");
            }
            //sb.AppendLine(Enfriar() + "\n");

            return sb.ToString();
        }

        public override string Enfriar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Funcionalidad: Congelar. \n");
            return sb.ToString();
        }

        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio} con una potencia de {this.Potencia}" +
                $" Watts con capacidad máxima de {this.Capacidad} Lts. Contiene: ");
            if (this.fabricaHielo)
            {
                sb.AppendLine("Fabrica hielo: SI");
            }
            else
            {
                sb.AppendLine("Fabrica hielo: NO");
            }
            return sb.ToString();
        }
    }
}
