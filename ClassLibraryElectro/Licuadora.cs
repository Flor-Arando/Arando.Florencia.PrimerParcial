//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Licuadora : Electrodomestico
    {
        public bool tienePulsador { get; set; }
        public int CantNiveles { get; set; } 

        public bool TienePulsador
        {
            get { return tienePulsador; }
            set { this.tienePulsador = value; }
        }

        public int Nivel
        {
            get { return this.CantNiveles; }
            set { this.CantNiveles = value; }
        }
        
        public Licuadora() { }

        public Licuadora(string nombre, double precio, int potencia, double capacidad, int nivel, bool tienePulsador) : base(nombre, precio, potencia, capacidad)
        {
           this.tienePulsador = tienePulsador;
           this.CantNiveles = nivel;
        }


        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar()); // reutiliza el metodo de padre
            sb.AppendLine("Tiene Pulsador:" + this.tienePulsador);
            sb.AppendLine("Nivel:" + this.CantNiveles);

            return sb.ToString();
        }

        // TODO: crear enum A+ A++ A+++ para metodo
        public void Picar() { }
        public void Licuar() { }
        public void Mezclar() { }
    }
}
