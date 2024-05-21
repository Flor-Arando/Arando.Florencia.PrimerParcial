using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Horno : Cocina
    {
        public bool temporizador { get; set; }
       // public bool parrillas { get; set; }
        public bool luzInterior { get; set; }
        public Horno() { }

        public bool Temporizador
        {
            get { return this.temporizador; }
            set { this.temporizador = value; }
        }
       
        public bool LuisInterior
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
            sb.AppendLine("Temporizador: " + this.temporizador);          
            sb.AppendLine("Luz interior: " + this.luzInterior);
            
            return sb.ToString();
        }

        public void Hornear() { }
    }
}
