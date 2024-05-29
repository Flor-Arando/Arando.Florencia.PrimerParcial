
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Microondas : Electrodomestico
    {
        private bool tieneLuzInterior { get; set; }
        private bool grillElectrico { get; set; }

        public bool TieneLuzInterior
        {
            get { return this.tieneLuzInterior; }
            set { this.tieneLuzInterior = value;}
        }

        public bool GrillElectrico
        {
            get { return this.grillElectrico; }
            set { this.grillElectrico = value;}
        }
   
        public Microondas() { }

        public Microondas(string nombre, double precio, int potencia, double capacidad, bool tieneLuzInterior, bool grillElectrico) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneLuzInterior = tieneLuzInterior;
            this.grillElectrico = grillElectrico;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Contiene:");
            sb.AppendLine("Tiene Luz Interior:" + this.TieneLuzInterior);
            sb.AppendLine("Tiene Grill Eléctrico:" + this.GrillElectrico);
            sb.AppendLine(Funcion() + "\n");
            return sb.ToString();
        }

        public string Funcion()
        {
            StringBuilder sb = new StringBuilder();
           
            sb.AppendLine("Funcionalidad: Calentar y descongelar.\n");

            return sb.ToString();
        }

        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Descripción:");
            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio}$ con una potencia de {this.Potencia}" +
                $" Watts con capacidad máxima de {this.Capacidad} Lts. Puede contener: ");
            if (this.TieneLuzInterior)
            {
                sb.AppendLine("Luz Interior: SI");
            }
            else
            {
                sb.AppendLine("Luz Interior: NO");
            }
            if (this.GrillElectrico)
            {
                sb.AppendLine("Grill Eléctrico: SI");
            }
            else
            {
                sb.AppendLine("Grill Eléctrico: NO");
            }

            return sb.ToString();

        }

    }
}
