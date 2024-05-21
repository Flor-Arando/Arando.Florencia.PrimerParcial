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
        public int nivel { get; set; } // modificar a enum A+ A++ A+++

        public bool TienePulsador
        {
            get { return tienePulsador; }
            set { this.tienePulsador = value; }
        }

        public int Nivel
        {
            get { return this.nivel; }
            set { this.nivel = value; }
        }
        
        public Licuadora() { }

        public Licuadora(string nombre, double precio, int potencia, double capacidad, int nivel, bool tienePulsador) : base(nombre, precio, potencia, capacidad)
        {
           this.tienePulsador = tienePulsador;
           this.nivel = nivel;
        }


        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar()); // reutiliza el metodo de padre
            sb.AppendLine("Tiene Pulsador:" + this.tienePulsador);
            sb.AppendLine("Nivel:" + this.nivel);

            return sb.ToString();
        }

        public void Picar() { }
        public void Licuar() { }
        public void Mezclar() { }
    }
}
