
using Entidades;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Microondas : Electrodomestico, IElectrodomestico
    {
        private bool pantallaTactil;
        private bool grillElectrico;

        public bool PantallaTactil
        {
            get { return this.pantallaTactil; }
            set { this.pantallaTactil = value;}
        }

        public bool GrillElectrico
        {
            get { return this.grillElectrico; }
            set { this.grillElectrico = value;}
        }
   
        public Microondas() { }

        // Otra sobrecarga que reciba un parámetro menos (sin grillElectrico).
        public Microondas(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool pantallaTactil) : base(id, tipo, nombre, precio, potencia, capacidad)
        {
            this.pantallaTactil = pantallaTactil;
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Microondas(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool pantallaTactil, bool grillElectrico) : this(id, tipo, nombre, precio, potencia, capacidad, pantallaTactil)
        {         
            this.grillElectrico = grillElectrico;
        }
            
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            sb.AppendLine("Pantalla Táctil: " + (this.pantallaTactil ? "SI" : "NO"));
            sb.AppendLine("Grill Eléctrico: " + (this.grillElectrico ? "SI" : "NO"));

            return sb.ToString();
        }


        // Método para calcular el tiempo de calentamiento basado en la cantidad de comida (en gramos)
        public double CalcularTiempoCalentamiento(int cantidadGramos)
        {
            double calculo = cantidadGramos / this.Potencia * 1.5;
            double resultadoEnMin = calculo / 60;          

            return Math.Round(resultadoEnMin, 2); // Tiempo de calentamiento básico
        }

        // Sobrecarga de método para calcular el tiempo de calentamiento con tipo de comida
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

            double calculo = cantidadGramos / (double)this.Potencia * factorTipoComida;
            double resultadoEnMin = calculo / 60;

            return Math.Round(resultadoEnMin, 2);
        }

        public override string Funcionalidad()
        {
            return "Funcionalidad: Calentar y descongelar.\n";
        }

        public override string Descripcion()
        {           
            return $"Descripción: Microondas de un diseño clásico. Viene con bandeja giratoria y ventana en la puerta para poder controlar las comidas.\n{DemoCalentamiento()}";
        }

        // Demostración de los tiempos de calentamiento:
        public string DemoCalentamiento()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Demo extra en tiempos de calentamiento:");
            sb.AppendLine($"- 1 kg de comida sólida: {CalcularTiempoCalentamiento(1000, EtipoComida.Solido)} minutos.");
            sb.AppendLine($"- 1 L de comida líquida: {CalcularTiempoCalentamiento(1000, EtipoComida.Líquido)} minutos.");
            sb.AppendLine($"- 500 g de comida congelada: {CalcularTiempoCalentamiento(500, EtipoComida.Congelado)} minutos.");
            sb.AppendLine($"- 750 gr sobre cualquier tipo de comida: {CalcularTiempoCalentamiento(750)} minutos.");

            return sb.ToString();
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

                return otroMicroondas is not null && this.pantallaTactil == otroMicroondas.pantallaTactil && this.grillElectrico == otroMicroondas.grillElectrico;
            }

            return false;           
        }

        // IMPLEMENTACIÓN DE INTERFACES
        public override string ModoEncendido()
        {
            return "Encendido Electrónico: Botón pulsador para encender el microondas.\n";
        }

        public override string ModoApagado()
        {
            return "Apagado Electrónico: Botón pulsador para apagar el microondas.";
        }

    }
}
