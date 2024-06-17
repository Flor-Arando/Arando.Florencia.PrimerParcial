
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
        private bool tieneRanuras;
        private int cantNiveles;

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

        // Otra sobrecarga que reciba un parámetro menos (sin cantNiveles).
        public Tostadora(string nombre, double precio, int potencia, double capacidad, bool tieneRanuras) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneRanuras = tieneRanuras;           
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Tostadora(string nombre, double precio, int potencia, double capacidad, bool tieneRanuras, int cantNiveles) : this(nombre, precio, potencia, capacidad, tieneRanuras)
        {         
            this.cantNiveles = cantNiveles;
        }


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());

            sb.AppendLine("Cantidad De Niveles: " + this.cantNiveles + "\n");
            sb.AppendLine("Contiene:");
            sb.AppendLine("Ranuras: " + (this.TieneRanuras ? "SI" : "NO"));

            return sb.ToString();
        }
      /*
        public override string ToString()
        {
            return $"{this.Nombre} - {this.Precio} $";
        }*/
        public override string Funcionalidad()
        {
            return "Funcionalidad: Tostar.";
        }

        public override string Descripcion()
        {
            return "Descripción: Tostadora fácil de limpiar ya que viene con bandeja de migas y posee levantamiento de pan automático para retirar el pan de forma rápida y sencilla.";
        }

        // Sobrecarga del operador ==
        public static bool operator ==(Tostadora tostadoraA, Tostadora tostadoraB)
        {
            return tostadoraA.Equals(tostadoraB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Tostadora tostadoraA, Tostadora tostadoraB)
        {
            return !(tostadoraA == tostadoraB);
        }
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Tostadora otraTostadora = electro as Tostadora;

                return otraTostadora is not null && this.tieneRanuras == otraTostadora.tieneRanuras && this.cantNiveles == otraTostadora.cantNiveles;

            }
            return false;


            

        }
    }
}
