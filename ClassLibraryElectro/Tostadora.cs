
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public sealed class Tostadora : Electrodomestico, IElectrodomestico
    {
        private bool tieneRanuras;
        private int nivelDeTostado;

        public bool TieneRanuras
        {
            get { return this.tieneRanuras; }
            set { this.tieneRanuras = value;}
        }

        public int NivelDeTostado
        {
            get { return this.nivelDeTostado;}
            set { this.nivelDeTostado = value;}
        }
        public Tostadora() { }

        // Constructor que recibe un parámetro menos (sin cantNiveles).
        public Tostadora(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool tieneRanuras) : base(id, tipo, nombre, precio, potencia, capacidad)
        {
            this.tieneRanuras = tieneRanuras;           
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Tostadora(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool tieneRanuras, int nivelDeTostado) : this(id, tipo, nombre, precio, potencia, capacidad, tieneRanuras)
        {         
            this.nivelDeTostado = nivelDeTostado;
        }


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());    
            sb.AppendLine("Ranuras: " + (this.tieneRanuras ? "SI" : "NO"));
            sb.AppendLine("Niveles De Tostado: " + this.nivelDeTostado);

            return sb.ToString();
        }

        public override string Funcionalidad()
        {
            return "Funcionalidad: Tostar.\n";
        }

        public override string Descripcion()
        {
            return "Descripción: Tostadora fácil de limpiar con bandeja de migas incluida y levantamiento de pan automático para retirar el pan de forma rápida y sencilla.\n";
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

                return otraTostadora is not null && this.tieneRanuras == otraTostadora.tieneRanuras && this.nivelDeTostado == otraTostadora.nivelDeTostado;

            }
            return false;
        }

        // IMPLEMENTACIÓN DE INTERFACES
        public override string ModoEncendido()
        {
            return "Encendido Manual: Palanca que se baja para iniciar el tostado.\n";
        }

        public override string ModoApagado()
        {
            return "Apagado Automático: La tostadora se apaga automáticamente cuando el ciclo de tostado termina.";
        }
    }
}
