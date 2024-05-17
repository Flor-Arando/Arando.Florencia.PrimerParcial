using ClassLibraryElectro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Heladera : Electrodomestico
    {
        public bool tieneCongelador;
        public bool tieneDispenserDeAgua;
        public bool luzInterior;

        public Heladera() { }

        public Heladera(string nombre, double precio, int potencia, double capacidad, bool tieneCongelador, bool tieneDispenserDeAgua, bool luzInterior) : base (nombre, precio, potencia, capacidad)
        {
            this.tieneCongelador = tieneCongelador;
            this.tieneDispenserDeAgua = tieneDispenserDeAgua;
            this.luzInterior = luzInterior;
        }

        public Heladera(string nombre, double precio, int potencia, double capacidad, bool tieneDispenserDeAgua, bool luzInterior) : base(nombre, precio, potencia, capacidad)
        {
            this.tieneDispenserDeAgua = tieneDispenserDeAgua;
            this.luzInterior = luzInterior;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Contiene Congelador: " + this.tieneCongelador);
            sb.AppendLine("Contiene Dispenser De Agua: " + this.tieneDispenserDeAgua);
            sb.AppendLine("Contiene Luz Interior: " + this.luzInterior);
           
            return sb.ToString();
        }

        public string Enfriar() // TODO: sobrecargar método ?
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Funcionalidad: Enfriar ");
            return stringBuilder.ToString();
        }
    }
}
