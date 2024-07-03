
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Clase derivada Cocina que hereda de Clase base Electrodoméstico.
    /// </summary>
    public class Cocina : Electrodomestico , IElectrodomestico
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

        /// <summary>
        /// Constructor a elección: necesario que este vacío para serializar / deserializar XML.
        /// </summary>
        public Cocina() { }

        /// <summary>
        /// Constructor que recibe un parámetro menos (sin conexión).
        /// </summary>
        /// <param name="id">Identificador del electrodoméstico</param>
        /// <param name="tipo">Tipo del electrodoméstico</param>
        /// <param name="nombre">Nombre del electrodoméstico Cocina.</param>
        /// <param name="precio">Precio del electrodoméstico Cocina.</param>
        /// <param name="potencia">Potencia del electrodoméstico Cocina.</param>
        /// <param name="capacidad">Capacidad del electrodoméstico Cocina.</param>
        /// <param name="etipoDeUso">Tipo de uso del electrodoméstico Cocina.</param>
        public Cocina(int id, string tipo, string nombre,double precio, int potencia, double capacidad, EtipoDeUso etipoDeUso) 
                        : base(id, tipo, nombre, precio, potencia, capacidad)
        {
            this.etipoDeUso = etipoDeUso;
        }

        /// <summary>
        /// Constructor que recibe tantos parámetros como atributos tenga la clase.
        /// </summary>
        /// <param name="id">Identificador del electrodoméstico</param>
        /// <param name="tipo">Tipo del electrodoméstico</param>
        /// <param name="nombre">Nombre del electrodoméstico Cocina.</param>
        /// <param name="precio">Precio del electrodoméstico Cocina.</param>
        /// <param name="potencia">Potencia del electrodoméstico Cocina.</param>
        /// <param name="capacidad">Capacidad del electrodoméstico Cocina.</param>
        /// <param name="etipoDeUso">Tipo de uso del electrodoméstico Cocina.</param>
        /// <param name="etipoDeConexion">Tipo de conexión del electrodoméstico Cocina</param>
        public Cocina(int id, string tipo, string nombre, double precio, int potencia, double capacidad, EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion)
                        : this (id, tipo, nombre, precio, potencia, capacidad, etipoDeUso)
        {
            this.etipoDeConexion = etipoDeConexion;
        }

        /// <summary>
        /// Devuelve una cadena de caracteres que representa el objeto actual.
        /// </summary>
        /// <returns>Una cadena que contiene la información del electrodoméstico cocina, incluyendo el tipo de uso y el tipo de conexión.</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());           
            sb.AppendLine("Tipo De Uso: " + this.etipoDeUso);
            sb.AppendLine("Tipo De Conexión: " + this.etipoDeConexion);

            return sb.ToString();
        }

        /// <summary>
        /// Proporciona la funcionalidad específica de la cocina.
        /// </summary>
        /// <returns>Una cadena que describe la funcionalidad de la cocina.</returns>
        public override string Funcionalidad()
        {
            return "Funcionalidad: Calentar y cocinar.\n";
        }

        /// <summary>
        /// Proporciona una descripción específica de la cocina.
        /// </summary>
        /// <returns>Una cadena que describe la cocina.</returns>
        public override string Descripcion()
        {
            return "Descripción: Una cocina de diseño clásico y de fácil limpieza.\n";
        }

        /// <summary>
        /// Compara dos cocinas para determinar si son iguales.
        /// </summary>
        /// <param name="cocinaA">Primera cocina a comparar.</param>
        /// <param name="cocinaB">Segunda cocina a comparar.</param>
        /// <returns>True si las cocinas son iguales de lo contrario False.</returns>
        public static bool operator ==(Cocina cocinaA, Cocina cocinaB)
        {
            return cocinaA.Equals(cocinaB);
        }

        /// <summary>
        /// Compara dos cocinas para determinar si son diferentes.
        /// </summary>
        /// <param name="cocinaA">Primera cocina a comparar.</param>
        /// <param name="cocinaB">Segunda cocina a comparar.</param>
        /// <returns>True si las cocinas son diferentes de lo contrario False.</returns>
        public static bool operator !=(Cocina cocinaA, Cocina cocinaB)
        {
            return !(cocinaA == cocinaB);
        }

        /// <summary>
        /// Determina si la cocina especificada es igual a la cocina actual.
        /// </summary>
        /// <param name="electro">El objeto Electrodoméstico con el que se va a comparar.</param>
        /// <returns>True si la cocina especificada es igual a la cocina actual de lo contrario False</returns>
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Cocina otraCocina = electro as Cocina;

                return otraCocina is not null && this.EtipoDeUso == otraCocina.EtipoDeUso && this.EtipoDeConexion == otraCocina.EtipoDeConexion;
            }
            return false;
        }

        // IMPLEMENTACIÓN DE INTERFACES
        public override string ModoEncendido()
        {
            return "Encendido Manual: Botón giratorio para encender los quemadores.\n";
        }

        public override string ModoApagado()
        {
            return "Apagado Manual: Girar el botón a la posición de apagado.";
        }


    }
}
