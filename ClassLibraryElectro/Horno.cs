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

        // Otra sobrecarga que reciba un parámetro menos (sin luzInterior).
        public Horno(string nombre, double precio, int potencia, double capacidad,
           EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion, bool temporizador) : base(nombre, precio, potencia, capacidad, etipoDeUso,etipoDeConexion)
        {
            this.temporizador = temporizador;    
            
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Horno(string nombre, double precio, int potencia, double capacidad,
           EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion, bool temporizador,
           bool luzInterior) : this(nombre, precio, potencia, capacidad, etipoDeUso, etipoDeConexion, temporizador)
        {           
            this.luzInterior = luzInterior;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            
            sb.Append(base.ToString() + "\n");
            
            sb.AppendLine("Contiene:");
            sb.AppendLine("Temporizador: " + (this.temporizador ? "SI" : "NO"));
            sb.AppendLine("Luz Interior: " + (this.luzInterior ? "SI" : "NO"));
          
            return sb.ToString();
        }
      /*
        public override string ToString()
        {
            return base.ToString();
        }*/

        public override string Funcionalidad()
        {
            return "Funcionalidad: Hornear.\n";
        }

        public override string Descripcion()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("Descripción: Horno enlozado de uso muy sencillo, con termostato incluido que garantiza la estabilidad de la temperatura y de fácil limpieza.");          

            return sb.ToString();
        }

        // Sobrecarga del operador ==
        public static bool operator ==(Horno hornoA, Horno hornoB)
        {
            return hornoA.Equals(hornoB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Horno hornoA, Horno hornoB)
        {
            return !(hornoA == hornoB);
        }
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Horno otroHorno = electro as Horno;

                return otroHorno is not null && this.temporizador == otroHorno.temporizador && this.luzInterior == otroHorno.luzInterior;
            }

            return false;           
        }
    }
}
