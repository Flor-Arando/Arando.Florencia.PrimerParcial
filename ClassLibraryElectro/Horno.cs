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
        public Horno() { }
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
            sb.AppendLine("Contiene:");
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
          
            //sb.AppendLine(Cocinar() + "\n");
            return sb.ToString();
        }

        public string Prender(EtipoDeConexion etipoDeConexion, EtipoDeUso etipoDeUso)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Prende solamente utilizando {etipoDeConexion} y es solo de uso {etipoDeUso}.\n");

            return sb.ToString();
        }

        public override string Cocinar()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Funcionalidad: Hornear.\n");

            return sb.ToString();
        }

        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Descripción:");
            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio} con una potencia de {this.Potencia}" +
                 $" Watts con capacidad máxima son {this.Capacidad} Lts. Contiene: ");          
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
                sb.AppendLine("Contiene Luz Interior: SI. ");
            }
            else
            {
                sb.AppendLine("Contiene Luz Interior: NO. ");
            }
            sb.Append(Prender(this.EtipoDeConexion, this.EtipoDeUso));

            return sb.ToString();
        }
     
    }
}
