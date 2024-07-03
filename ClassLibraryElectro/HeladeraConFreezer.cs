using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Clase derivada Heladera con Freezer que hereda de la clase Heladera.
    /// </summary>
    public class HeladeraConFreezer : Heladera
    {
        private bool fabricaHielo;
        private bool noFrost;
        public bool FabricaHielo
        {
            get { return this.fabricaHielo;}
            set { this.fabricaHielo = value;}
        }
        public bool NoFrost
        {
            get { return this.noFrost; }
            set { this.noFrost = value;}
        }
        /// <summary>
        /// Constructor a elección: necesario que este vacío para serializar / deserializar XML.
        /// </summary>
        public HeladeraConFreezer() { }

        /// <summary>
        /// Constructor que recibe un parámetro menos (sin noFrost).
        /// </summary>
        /// <param name="id">Identificador de la heladera con freezer.</param>
        /// <param name="tipo">Tipo heladera con freezero</param>
        /// <param name="nombre">Nombre de la heladera con freezer.</param>
        /// <param name="precio">Precio de la heladera con freezer.</param>
        /// <param name="potencia">Potencia de la heladera con freezer.</param>
        /// <param name="capacidad">Capacidad de la heladera con freezer.</param>
        /// <param name="tieneDispenserDeAgua">Indica si la heladera tiene un dispensador de agua.</param>
        /// <param name="luzInterior">Indica si la heladera tiene incorporada luz interior.</param>
        /// <param name="fabricaHielo">Indica si la heladera fabrica hielo.</param>
        public HeladeraConFreezer(int id, string tipo,string nombre, double precio, int potencia, double capacidad, 
                                    bool tieneDispenserDeAgua, bool luzInterior, bool fabricaHielo) : base(id, tipo, nombre, precio, potencia, capacidad, tieneDispenserDeAgua, luzInterior)
   
        {
            this.fabricaHielo = fabricaHielo;
        }

        /// <summary>
        /// Constructor que recibe tantos parámetros como atributos tenga la clase.
        /// </summary>
        /// <param name="id">Identificador de la heladera con freezer.</param>
        /// <param name="tipo">Tipo heladera con freezero</param>
        /// <param name="nombre">Nombre de la heladera con freezer.</param>
        /// <param name="precio">Precio de la heladera con freezer.</param>
        /// <param name="potencia">Potencia de la heladera con freezer.</param>
        /// <param name="capacidad">Capacidad de la heladera con freezer.</param>
        /// <param name="tieneDispenserDeAgua">Indica si la heladera tiene un dispensador de agua.</param>
        /// <param name="luzInterior">Indica si la heladera tiene incorporada luz interior.</param>
        /// <param name="fabricaHielo">Indica si la heladera con freezer fabrica hielo.</param>
        /// <param name="noFrost">Indica si la heladera con freezer tiene tecnología No Frost.</param>
        public HeladeraConFreezer(int id, string tipo, string nombre, double precio, int potencia, double capacidad,
                                    bool tieneDispenserDeAgua, bool luzInterior, bool fabricaHielo, bool noFrost) : this(id, tipo, nombre, precio, potencia, capacidad, tieneDispenserDeAgua,
                                        luzInterior,fabricaHielo)
        {
            this.noFrost = noFrost;          
        }

        /// <summary>
        /// Muestra información sobre la heladera con freezer.
        /// </summary>
        /// <returns>Una cadena que contiene información detallada sobre la heladera con freezer.</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            sb.AppendLine("Fabrica hielo: " + (this.fabricaHielo ? "SI" : "NO"));
            sb.AppendLine("No Frost: " + (this.noFrost ? "SI" : "NO"));

            return sb.ToString();
        }

        /// <summary>
        /// Proporciona la funcionalidad específica.
        /// </summary>
        /// <returns>Describe la funcionalidad de la heladera con freezer.</returns>
        public override string Funcionalidad()
        {
            return "Funcionalidad: Enfriar y Congelar.\n";
        }

        /// <summary>
        /// Proporciona una descripción específica.
        /// </summary>
        /// <returns>Una cadena que describe la heladera con freezer.</returns>
        public override string Descripcion()
        {
            return "Descripción: Heladera con refrigerador elegante y compacto para conservar alimentos y bebidas de forma práctica y organizada.\n";
        }

        /// <summary>
        /// Compara dos heladeras con freezer para determinar si son iguales.
        /// </summary>
        /// <param name="helaConFreezerA">Primera heladera con freezer a comparar.</param>
        /// <param name="helaConFreezerB">Segunda heladera con freezer a comparar.</param>
        /// <returns>true si las heladeras con freezer son iguales de lo contrario false.</returns>
        public static bool operator ==(HeladeraConFreezer helaConFreezerA, HeladeraConFreezer helaConFreezerB)
        {
            return helaConFreezerA.Equals(helaConFreezerB);
        }

        /// <summary>
        /// Compara dos heladeras con freezer para determinar si son diferentes.
        /// </summary>
        /// <param name="helaConFreezerA">Primera heladera con freezer a comparar.</param>
        /// <param name="helaConFreezerB">Segunda heladera con freezer a comparar.</param>
        /// <returns>true si las heladeras con freezer son diferentes de lo contrario false.</returns>
        public static bool operator !=(HeladeraConFreezer helaConFreezerA, HeladeraConFreezer helaConFreezerB)
        {
            return !(helaConFreezerA == helaConFreezerB);
        }

        /// <summary>
        /// Determina si la heladera con freezer especificada es igual a la heladera con freezer actual.
        /// </summary>
        /// <param name="electro">objeto con el que se va a comparar.</param>
        /// <returns>true si la heladera con freezer especificada es igual a la actual, de lo contrario false.</returns>
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                HeladeraConFreezer otraHelaConFreezer = electro as HeladeraConFreezer;

                return otraHelaConFreezer is not null && this.fabricaHielo == otraHelaConFreezer.fabricaHielo && this.noFrost == otraHelaConFreezer.noFrost;
            }
            return false;            
        }
    }
}
