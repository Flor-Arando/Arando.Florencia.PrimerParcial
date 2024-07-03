using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Horno : Cocina
    {
        private bool temporizador;
        private bool termostato;

        public bool Temporizador
        {
            get { return this.temporizador; }
            set { this.temporizador = value; }
        }

        public bool Termostato
        {
            get { return this.termostato; }
            set { this.termostato = value; }
        }

        // Constructor a elección: necesario que este vacío para serializar / deserializar XML.
        public Horno() { }

        // Constructor que recibe un parámetro menos (sin luzInterior).
        public Horno(int id, string tipo, string nombre, double precio, int potencia, double capacidad,
                    EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion, bool temporizador) : base(id, tipo, nombre, precio, potencia, capacidad, etipoDeUso, etipoDeConexion)
        {
            this.temporizador = temporizador;          
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase. id
        public Horno(int id, string tipo, string nombre, double precio, int potencia, double capacidad,
                    EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion, bool temporizador,
                      bool termostato) : this(id, tipo, nombre, precio, potencia, capacidad, etipoDeUso, etipoDeConexion, temporizador)
        {
            this.termostato = termostato;          
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.ToString());
            sb.AppendLine("Temporizador: " + (this.temporizador ? "SI" : "NO"));
            sb.AppendLine("Termostato: " + (this.termostato ? "SI" : "NO"));
            
            return sb.ToString();
        }

        public override string Funcionalidad()
        {
            return "Funcionalidad: Hornear.\n";
        }

        public override string Descripcion()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("Descripción: Horno enlozado de uso muy sencillo, práctico y de fácil limpieza.\n");

            return sb.ToString();
        }

        // Sobrecarga del operador ==
        public static bool operator ==(Horno hornoA, Horno hornoB)
        {
            return hornoA.Equals(hornoB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Horno hornoA, Horno hornoB)
        {
            return !(hornoA == hornoB);
        }
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Horno otroHorno = electro as Horno;

                return otroHorno is not null && this.temporizador == otroHorno.temporizador && this.termostato == otroHorno.termostato;
            }

            return false;
        }
        // IMPLEMENTACIÓN DE INTERFACES
        public override string ModoEncendido()
        {
            return "Encendido Manual/Electrónico: Botón giratorio o botón electrónico para encender el horno.\n";
        }

        public override string ModoApagado()
        {
            return "Apagado Manual/Electrónico: Girar el botón a la posición de apagado o presionar el botón de apagado.";
        }

    }
}
