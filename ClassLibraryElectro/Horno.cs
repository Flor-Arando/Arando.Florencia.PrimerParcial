using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Horno : Cocina
    {
        private bool temporizador { get; set; }
        private bool luzInterior { get; set; }
        public Horno() { }

        public bool Temporizador
        {
            get { return this.temporizador; }
            set { this.temporizador = value; }
        }
       
        public bool LuzInterior
        {
            get { return this.luzInterior; }
            set { this.luzInterior = value; }
        }
        public Horno(string nombre, double precio, int potencia, double capacidad,
           EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion, bool temporizador, 
           bool luzInterior) : base(nombre, precio, potencia, capacidad, etipoDeUso,etipoDeConexion)
        {
            this.temporizador = temporizador;    
            this.luzInterior = luzInterior;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            if (this.temporizador)
            {
                sb.AppendLine("Temporizador: SI");
            }
            else
            {
                sb.AppendLine("Temporizador: NO");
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

        public string Prender(EtipoDeConexion etipoDeConexion, EtipoDeUso etipoDeUso)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Prende solamente utilizando {etipoDeConexion} y es solo de uso {etipoDeUso}.");

            return sb.ToString();
        }

        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"Este producto {this.nombre} tiene un valor de {this.precio} con una potencia de {this.potencia}" +
                 $" Watts con capacidad máxima son {this.capacidad} Lts.");
            Prender(this.EtipoDeConexion, this.EtipoDeUso);
            if (this.temporizador)
            {
                sb.AppendLine("Temporizador: SI");
            }
            else
            {
                sb.AppendLine("Temporizador: NO");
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

        public void Hornear() { }
    }
}
