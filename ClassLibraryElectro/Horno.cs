using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Horno : Cocina
    {
        public bool temporizador;
        public bool parrillas;
        public bool luzInterior;
        public Horno() { }

        public Horno(bool temporizador, bool parrillas, bool luzInterior)
        {
            this.temporizador = temporizador;
            this.parrillas = parrillas;
            this.luzInterior = luzInterior;
        }

        public Horno(string nombre, double precio, int potencia, double capacidad,
           EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion, bool temporizador, bool parrillas, 
           bool luzInterior) : base(nombre, precio, potencia, capacidad, etipoDeUso,etipoDeConexion)
        {
            this.temporizador = temporizador;
            this.parrillas = parrillas;
            this.luzInterior = luzInterior;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Temporizador: " + this.temporizador);
            sb.AppendLine("Parrillas: " + this.parrillas);
            sb.AppendLine("Luz interior: " + this.luzInterior);
            
            return sb.ToString();
        }

        public void Hornear() { }
    }
}
