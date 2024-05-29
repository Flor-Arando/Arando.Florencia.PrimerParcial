
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public sealed class Tostadora : Electrodomestico
    {
        private bool tieneRanuras { get; set; }
        private int cantNiveles { get; set; }

        public bool TieneRanuras
        {
            get { return this.tieneRanuras; }
            set { this.tieneRanuras = value;}
        }

        public int CantNiveles
        {
            get { return this.cantNiveles;}
            set { this.cantNiveles = value;}
        }
        public Tostadora() { }

        public Tostadora(string nombre, double precio, int potencia, double capacidad, bool tieneRanuras, int nivel) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneRanuras = tieneRanuras;
            this.cantNiveles = nivel;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Contiene:");
            if (this.tieneRanuras)
            {
                sb.AppendLine("Ranuras: SI");
            }
            else
            {
                sb.AppendLine("Ranuras: NO");
            }
            sb.AppendLine("Cantidad De Niveles: " + this.cantNiveles);
            sb.AppendLine(Tostar() + "\n");
            return sb.ToString();
        }

        public string Tostar()
        {
            StringBuilder sb = new StringBuilder();
          
            sb.AppendLine("Funcionalidad: Tostar." + "\n");

            return sb.ToString();
        }
        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Descripción:");
            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio}$ con una potencia de {this.Potencia}" +
                $" Watts con capacidad máxima de {this.Capacidad} Lts. Puede contener:");
            sb.AppendLine($"Cantidad De Niveles: {this.cantNiveles}");
            if (this.tieneRanuras)
            {
                sb.AppendLine("Ranuras: SI");
            }
            else
            {
                sb.AppendLine("Ranuras: NO");
            }
          
            return sb.ToString();

        }
    }
}
