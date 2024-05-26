//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace Entidades
{
    public class Heladera : Electrodomestico
    {
        private bool tieneDispenserDeAgua { get; set; }
        private bool luzInterior { get; set; }
      
        public bool TieneDispenserDeAgua
        {
            get { return this.tieneDispenserDeAgua; }
            set { this.tieneDispenserDeAgua = value; }
        }
        public bool LuzInterior
        {
            get { return this.luzInterior; }
            set { this.luzInterior = value; }
        }
        
        public Heladera() { }

        public Heladera(string nombre, double precio, int potencia, double capacidad, bool tieneDispenserDeAgua, bool luzInterior) : base (nombre, precio, potencia, capacidad)
        {
            
            this.tieneDispenserDeAgua = tieneDispenserDeAgua;
            this.luzInterior = luzInterior;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            if (this.tieneDispenserDeAgua)
            {
                sb.AppendLine("Dispenser De Agua: SI");
            }
            else
            {
                sb.AppendLine("Dispenser De Agua: NO");
            }
            if (this.luzInterior)
            {
                sb.AppendLine("Contiene Luz Interior: SI");
            }
            else
            {
                sb.AppendLine("Contiene Luz Interior: NO");
            }

            return sb.ToString();
        }

        public override string Operar() // ok
        {           
            StringBuilder sb = new StringBuilder();

            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio}$ con una potencia de {this.Potencia}" +
                $" Watts con capacidad máxima de {this.Capacidad} Lts. También puede contener: ");

            if (this.tieneDispenserDeAgua)
            {
                sb.AppendLine("Dispenser De Agua: SI");
            }
            else
            {
                sb.AppendLine("Dispenser De Agua: NO");
            }
            if (this.luzInterior)
            {
                sb.AppendLine("Luz Interior: SI");
            }
            else
            {
                sb.AppendLine("Luz Interior: NO");
            }

            return sb.ToString();
        }
    
    }
}
