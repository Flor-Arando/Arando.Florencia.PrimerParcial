
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Clase derivada Heladera que hereda de Clase base Electrodoméstico.
    /// </summary>
    public class Heladera : Electrodomestico, IElectrodomestico
    {
        private bool tieneDispenserDeAgua;
        private bool luzInterior;
      
        public bool TieneDispenserDeAgua
        {
            get { return this.tieneDispenserDeAgua; }
            set { this.tieneDispenserDeAgua = value; }
        }
        public bool LuzInterior
        {
            get { return this.luzInterior; }
            set { this.luzInterior = value; }
        }

        /// <summary>
        /// Constructor a elección: necesario que este vacío para serializar / deserializar XML.
        /// </summary>
        public Heladera() { }

        /// <summary>
        /// Constructor que recibe un parámetro menos (sin luzInterior).
        /// </summary>
        ///  /// <param name="id">Identificador de la heladera</param>
        /// <param name="tipo">Tipo heladera</param>
        /// <param name="nombre">Nombre de la heladera.</param>
        /// <param name="precio">Precio de la heladera.</param>
        /// <param name="potencia">Potencia de la heladera.</param>
        /// <param name="capacidad">Capacidadde la heladera.</param>
        /// <param name="tieneDispenserDeAgua">Indica si la heladera tiene un dispensador de agua.</param>
        public Heladera(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool tieneDispenserDeAgua) : base (id, tipo, nombre, precio, potencia, capacidad)
        {           
            this.tieneDispenserDeAgua = tieneDispenserDeAgua;
        }

        /// <summary>
        /// Constructor que recibe tantos parámetros como atributos tenga la clase.
        /// </summary>
        /// <param name="id">Identificador de la heladera</param>
        /// <param name="tipo">Tipo heladera</param>
        /// <param name="nombre">Nombre de la heladera.</param>
        /// <param name="precio">Precio de la heladera.</param>
        /// <param name="potencia">Potencia de la heladera.</param>
        /// <param name="capacidad">Capacidadde la heladera.</param>
        /// <param name="tieneDispenserDeAgua">Indica si la heladera tiene un dispensador de agua.</param>
        /// <param name="luzInterior">Indica si la heladera tiene incorporada luz interior.</param>
        public Heladera(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool tieneDispenserDeAgua, bool luzInterior) : this(id, tipo, nombre, precio, potencia, capacidad, tieneDispenserDeAgua)
        {
            this.luzInterior = luzInterior;
        }

        /// <summary>
        /// Muestra información sobre la heladera.
        /// </summary>
        /// <returns>Una cadena que contiene información detallada sobre la heladera, incluyendo si tiene dispensador de agua y luz interior.</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            sb.AppendLine("Dispenser De Agua: " + (this.tieneDispenserDeAgua ? "SI" : "NO"));
            sb.AppendLine("Contiene Luz Interior: " + (this.luzInterior ? "SI" : "NO"));

            return sb.ToString();
        }

        /// <summary>
        /// Proporciona la funcionalidad específica de la heladera.
        /// </summary>
        /// <returns>Describe la funcionalidad de la heladera.</returns>
        public override string Funcionalidad()
        {
            return "Funcionalidad: Enfriar.\n";
        }

        /// <summary>
        /// Proporciona una descripción específica de la heladera.
        /// </summary>
        /// <returns>Una cadena que describe la heladera.</returns>
        public override string Descripcion()
        {
            return "Descripción: Heladera de un diseño fino e innovador que combina en cualquier tipo de cocina.\n";
        }

        /// <summary>
        /// Compara dos heladeras para determinar si son iguales.
        /// </summary>
        /// <param name="heladeraA">Primera heladera a comparar.</param>
        /// <param name="heladeraB">Segunda heladera a comparar.</param>
        /// <returns>true si las heladeras son iguales de lo contrario false.</returns>
        public static bool operator ==(Heladera heladeraA, Heladera heladeraB)
        {
            return heladeraA.Equals(heladeraB);
        }

        /// <summary>
        /// Compara dos heladeras para determinar si son diferentes.
        /// </summary>
        /// <param name="heladeraA">Primera heladera a comparar.</param>
        /// <param name="heladeraB">Segunda heladera a comparar.</param>
        /// <returns>true si las heladeras son diferentes de lo contrario false.</returns>
        public static bool operator !=(Heladera heladeraA, Heladera heladeraB)
        {
            return !(heladeraA == heladeraB);
        }

        /// <summary>
        /// Determina si la heladera especificada es igual a la heladera actual.
        /// </summary>
        /// <param name="electro">objeto con el que se va a comparar.</param>
        /// <returns>true si la heladera especificada es igual a la heladera actual de lo contrario false.</returns>
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Heladera otraHeladera = electro as Heladera;

                return otraHeladera is not null && this.tieneDispenserDeAgua == otraHeladera.tieneDispenserDeAgua && this.luzInterior == otraHeladera.luzInterior;
            }

            return false;           
        }

        // IMPLEMENTACIÓN DE INTERFACES
        public override string ModoEncendido()
        {
            return "Encendido Automático: Encendido automático al conectarla a la electricidad.\n";
        }

        public override string ModoApagado()
        {
            return "Apagado Manual: Desenchufar de la corriente eléctrica.";
        }

    }
}
