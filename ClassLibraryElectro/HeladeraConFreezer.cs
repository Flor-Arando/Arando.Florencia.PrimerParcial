using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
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
        public HeladeraConFreezer() { }

        // Otra sobrecarga que reciba un parámetro menos (sin noFrost).
        public HeladeraConFreezer(string nombre, double precio, int potencia, double capacidad, 
                                    bool tieneDispenserDeAgua, bool luzInterior, bool fabricaHielo) : base(nombre, precio, potencia, capacidad, tieneDispenserDeAgua, luzInterior)
   
        {
            this.fabricaHielo = fabricaHielo;
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public HeladeraConFreezer(string nombre, double precio, int potencia, double capacidad,
                                    bool tieneDispenserDeAgua, bool luzInterior, bool fabricaHielo, bool noFrost) : this(nombre, precio, potencia, capacidad, tieneDispenserDeAgua,
                                        luzInterior,fabricaHielo)
        {
            this.noFrost = noFrost;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            sb.AppendLine("Fabrica hielo: " + (this.fabricaHielo ? "SI" : "NO"));
            sb.AppendLine("No Frost: " + (this.noFrost ? "SI" : "NO"));

            return sb.ToString();
        }
     /*
        public override string ToString()
        {          
            return base.ToString();
        }*/

        public override string Funcionalidad()
        {
            return "Funcionalidad: Enfriar y Congelar.\n";
        }

        public override string Descripcion()
        {
            return "Descripción: Heladera con refrigerador elegante y compacto para conservar alimentos y bebidas de forma práctica y organizada.";
        }

        // Sobrecarga del operador ==
        public static bool operator ==(HeladeraConFreezer helaConFreezerA, HeladeraConFreezer helaConFreezerB)
        {
            return helaConFreezerA.Equals(helaConFreezerB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(HeladeraConFreezer helaConFreezerA, HeladeraConFreezer helaConFreezerB)
        {
            return !(helaConFreezerA == helaConFreezerB);
        }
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
