//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Licuadora : Electrodomestico, IElectrodomestico
    {
        private bool tienePulsador;
        private int cantVelocidades;

        public bool TienePulsador
        {
            get { return tienePulsador; }
            set { this.tienePulsador = value; }
        }

        public int CantVelocidades
        {
            get { return this.cantVelocidades; }
            set { this.cantVelocidades = value; }
        }
        
        public Licuadora() { }

        // Otra sobrecarga que reciba un parámetro menos (sin cantNiveles).
        public Licuadora(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool tienePulsador) : base(id, tipo, nombre, precio, potencia, capacidad)
        {
            this.tienePulsador = tienePulsador;
            
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Licuadora(int id, string tipo, string nombre, double precio, int potencia, double capacidad, bool tienePulsador, int cantVelocidades) : this(id, tipo, nombre, precio, potencia, capacidad, tienePulsador)
        {        
           this.cantVelocidades = cantVelocidades;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            
            sb.Append(base.ToString());
            sb.AppendLine($"Cantidad De Velocidades: {this.cantVelocidades}");
            sb.AppendLine("Pulsador: " + (this.tienePulsador ? "SI" : "NO"));

            return sb.ToString();
        }

        public override string Funcionalidad()
        {
            return "Funcionalidad: Picar, licuar y mezclar.\n";
        }
        public override string Descripcion()
        {
            return "Descripción: Licuadora de diseño moderno, fácil de manejar con detalles pulidos y gráficos impresos que le dan un estilo de primera calidad.\n";
        }

        // Sobrecarga del operador ==
        public static bool operator ==(Licuadora licuadoraA, Licuadora licuadoraB)
        {
            return licuadoraA.Equals(licuadoraB);
        }

        // Sobrecarga del operador !=
        public static bool operator !=(Licuadora licuadoraA, Licuadora licuadoraB)
        {
            return !(licuadoraA == licuadoraB);
        }
        public override bool Equals(Electrodomestico electro)
        {
            if (base.Equals(electro))
            {
                Licuadora otraLicuadora = electro as Licuadora;

                return otraLicuadora is not null && this.tienePulsador == otraLicuadora.tienePulsador && this.cantVelocidades == otraLicuadora.cantVelocidades;
            }

            return false;        
        }

        // IMPLEMENTACIÓN DE INTERFACES
        public override string ModoEncendido()
        {
            return "Encendido Electrónico: Botón para encender la licuadora.\n";
        }
        public override string ModoApagado()
        {
            return "Apagado Electrónico: Botón para apagar la licuadora.";
        }

        
    }
}
