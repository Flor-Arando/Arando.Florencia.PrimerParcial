
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Clase derivada Heladera que hereda de Clase base Electrodoméstico.
    /// </summary>
    public class Heladera : Electrodomestico
    {
        private bool tieneDispenserDeAgua;
        private bool luzInterior;
      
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

        // Otra sobrecarga que reciba un parámetro menos (sin luzInterior).
        public Heladera(string nombre, double precio, int potencia, double capacidad, bool tieneDispenserDeAgua) : base (nombre, precio, potencia, capacidad)
        {           
            this.tieneDispenserDeAgua = tieneDispenserDeAgua;
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Heladera(string nombre, double precio, int potencia, double capacidad, bool tieneDispenserDeAgua, bool luzInterior) : this(nombre, precio, potencia, capacidad, tieneDispenserDeAgua)
        {
            this.luzInterior = luzInterior;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            sb.AppendLine("Contiene:");
            sb.AppendLine("Dispenser De Agua: " + (this.tieneDispenserDeAgua ? "SI" : "NO"));
            sb.AppendLine("Contiene Luz Interior: " + (this.luzInterior ? "SI" : "NO"));           

            return sb.ToString();
        }

        /*
        public override string ToString()
        {            
            return $"{this.Nombre} - {this.Precio} $";
        }*/

        public override string Funcionalidad()
        {
            return "Funcionalidad: Enfriar.\n";
        }

        public override string Descripcion()
        {
            return "Descripción: Heladera de un diseño fino e innovador que combina en cualquier tipo de cocina.";
        }

        // Sobrecarga del operador ==
        public static bool operator ==(Heladera heladeraA, Heladera heladeraB)
        {
            return heladeraA.Equals(heladeraB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Heladera heladeraA, Heladera heladeraB)
        {
            return !(heladeraA == heladeraB);
        }
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Heladera otraHeladera = electro as Heladera;

                return otraHeladera is not null && this.tieneDispenserDeAgua == otraHeladera.tieneDispenserDeAgua && this.luzInterior == otraHeladera.luzInterior;
            }

            return false;           
        }

    }
}
