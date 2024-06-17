//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Cocina : Electrodomestico
    {
        private EtipoDeUso etipoDeUso;
        private EtipoDeConexion etipoDeConexion;
       
        public EtipoDeUso EtipoDeUso
        {
            get { return this.etipoDeUso; }
            set { this.etipoDeUso = value;}
        }

        public EtipoDeConexion EtipoDeConexion
        {
            get { return this.etipoDeConexion; }
            set { this .etipoDeConexion = value;}
        }

        // Otra sobrecarga a MI ELECCIÓN debido a que es necesario que este vacío para serializar / deserializar       
        public Cocina() { }

        
        // Otra sobrecarga que reciba un parámetro menos (sin conexión).
        public Cocina(string nombre,double precio, int potencia, double capacidad, EtipoDeUso etipoDeUso) : base(nombre, precio, potencia, capacidad)
        {
            this.etipoDeUso = etipoDeUso;
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Cocina(string nombre, double precio, int potencia, double capacidad, EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion) : this (nombre, precio, potencia, capacidad, etipoDeUso)
        {
            this.etipoDeConexion = etipoDeConexion;
        }

        // Otra sobrecarga a MI ELECCIÓN donde seteo los parametros de clase Cocina. Preg!
        public Cocina(string nombre, double precio, int potencia, double capacidad) : base(nombre, precio, potencia, capacidad)
        {
            this.Nombre = "Cocina";
            this.Precio = 0.0;
            this.Potencia = 0;
            this.Capacidad = 0.0;
                       
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            
            sb.AppendLine("Tipo De Uso: " + this.etipoDeUso);
            sb.AppendLine("Tipo De Conexión: " + this.etipoDeConexion);
                     
            return sb.ToString();
        }

        /// <summary>
        /// Implementación del método abstracto Funcionalidad().
        /// </summary>
        /// <returns> devuelve una cadena de texto.</returns>
        public override string Funcionalidad()
        {
            return "Funcionalidad: Calentar y cocinar.\n";
        }

        /// <summary>
        /// Implementación del método virtual Descripción().
        /// </summary>
        /// <returns> devuelve una cadena de texto.</returns>
        public override string Descripcion()
        {
            return "Descripción: Una cocina de diseño clásico con válvulas de seguridad y de fácil limpieza.";
        }

        // Sobrecarga del operador ==
        public static bool operator ==(Cocina cocinaA, Cocina cocinaB)
        {
            return cocinaA.Equals(cocinaB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Cocina cocinaA, Cocina cocinaB)
        {
            return !(cocinaA == cocinaB);
        }

        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Cocina otraCocina = electro as Cocina;

                return otraCocina is not null && this.EtipoDeUso == otraCocina.EtipoDeUso && this.EtipoDeConexion == otraCocina.EtipoDeConexion;
            }
            return false;
        }

    }
}
