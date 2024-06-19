
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Microondas : Electrodomestico
    {
        private bool tieneLuzInterior;
        private bool grillElectrico;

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

        // Otra sobrecarga que reciba un parámetro menos (sin grillElectrico).
        public Microondas(string nombre, double precio, int potencia, double capacidad, bool tieneLuzInterior) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneLuzInterior = tieneLuzInterior;
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Microondas(string nombre, double precio, int potencia, double capacidad, bool tieneLuzInterior, bool grillElectrico) : this(nombre, precio, potencia, capacidad, tieneLuzInterior)
        {         
            this.grillElectrico = grillElectrico;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());

            sb.AppendLine("Contiene:");
            sb.AppendLine("Luz Interior: " + (this.tieneLuzInterior ? "SI" : "NO"));
            sb.AppendLine("Grill Eléctrico: " + (this.grillElectrico ? "SI" : "NO"));

            return sb.ToString();
        }

        public override string Funcionalidad()
        {
            return "Funcionalidad: Calentar y descongelar.\n";
        }

        public override string Descripcion()
        {
            return "Descripción: Microondas de un diseño clásico. Viene con bandeja giratoria y ventana en la puerta para poder controlar las comidas.";
        }

        // sobrecarga de metodo para calentamiento:

         // Método para calcular el tiempo de calentamiento basado en la cantidad de comida (en gramos)
        public double CalcularTiempoCalentamiento(int cantidadGramos)
        {
            double resultado = cantidadGramos / (double)Potencia * 1.5;
            return resultado / 60.0; // Tiempo de calentamiento básico
        }

        // Sobrecarga del método para calcular el tiempo de calentamiento con tipo de comida
        public double CalcularTiempoCalentamiento(int cantidadGramos, EtipoComida eTipoComida)
        {
            double factorTipoComida;

            switch (eTipoComida)
            {
                case EtipoComida.Líquido:
                    factorTipoComida = 1.2;
                    break;
                case EtipoComida.Solido:
                    factorTipoComida = 1.5;
                    break;
                case EtipoComida.Congelado:
                    factorTipoComida = 2.0;
                    break;
                default:
                    factorTipoComida = 1.5;
                    break;
            }

            double resultado = cantidadGramos / (double)this.Potencia * factorTipoComida;

            return resultado / 60.0;
        }


        // Sobrecarga del operador ==
        public static bool operator ==(Microondas microondasA, Microondas microondasB)
        {
            return microondasA.Equals(microondasB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Microondas microondasA, Microondas microondasB)
        {
            return !(microondasA == microondasB);
        }
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Microondas otroMicroondas = electro as Microondas;

                return otroMicroondas is not null && this.tieneLuzInterior == otroMicroondas.tieneLuzInterior && this.grillElectrico == otroMicroondas.grillElectrico;
            }

            return false;

            
        }

    }
}
