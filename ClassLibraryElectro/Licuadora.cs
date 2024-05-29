//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Licuadora : Electrodomestico
    {
        private bool tienePulsador { get; set; }
        private int cantNiveles { get; set; } 

        public bool TienePulsador
        {
            get { return tienePulsador; }
            set { this.tienePulsador = value; }
        }

        public int CantNiveles
        {
            get { return this.cantNiveles; }
            set { this.cantNiveles = value; }
        }
        
        public Licuadora() { }

        public Licuadora(string nombre, double precio, int potencia, double capacidad, int nivel, bool tienePulsador) : base(nombre, precio, potencia, capacidad)
        {
           this.tienePulsador = tienePulsador;
           this.cantNiveles = nivel;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            
            sb.Append(base.Mostrar()); // reutiliza el metodo de padre
            sb.AppendLine("Contiene:");
            sb.AppendLine($"Cantidad De Niveles: {this.CantNiveles}");
            if (this.tienePulsador)
            {
                sb.AppendLine("Pulsador: SI");
            }
            else
            {
                sb.AppendLine("Pulsador: NO");
            }
            
            sb.AppendLine(Funcion() + "\n");

            return sb.ToString();
        }

        public string Funcion()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Funcionalidad: Picar, licuar y mezclar. \n");
            
            return sb.ToString();
        }
        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Descripción:");
            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio}$ con una potencia de {this.Potencia}" +
                $" Watts con capacidad máxima de {this.Capacidad} Lts. Puede incluir: ");
            sb.AppendLine($"Cantidad De Niveles: {this.CantNiveles}");
            if (this.tienePulsador)
            {
                sb.AppendLine("Pulsador: SI");
            }
            else
            {
                sb.AppendLine("Pulsador: NO");
            }
            
            return sb.ToString();

        }

    }
}
