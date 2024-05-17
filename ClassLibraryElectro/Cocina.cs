using ClassLibraryElectro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Cocina : Electrodomestico
    {
        public int cantidadQuemadores;
        public bool tieneHorno;
        private EtipoDeUso etipoDeUso;
        private EtipoDeConexion etipoDeConexion;

        public EtipoDeUso EtipoDeUso
        {
            get { return this.etipoDeUso; }
            set { this.etipoDeUso = value; }
        }

        public EtipoDeConexion EtipoDeConexion
        {
            get { return this.etipoDeConexion; }
            set { this.etipoDeConexion = value; }
        }

        public Cocina() { }

        public Cocina(string nombre, double precio, int potencia, double capacidad, int cantidadQuemadores, 
            bool tieneHorno, EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion):base(nombre, precio, potencia, capacidad)
        {
            this.cantidadQuemadores = cantidadQuemadores;
            this.tieneHorno = tieneHorno;
            this.etipoDeUso = etipoDeUso;
            this.etipoDeConexion = etipoDeConexion;
        }

        // Sobrecarga que recibe menos parametros que el anterior:
        // sin quemadores, sin tieneHorno para utilizarse en horno 
        public Cocina(string nombre, double precio, int potencia, double capacidad, 
            EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion) : base(nombre, precio, potencia, capacidad)
        {           
            this.etipoDeUso = etipoDeUso;
            this.etipoDeConexion = etipoDeConexion;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Cantidad De Quemadores: " + this.cantidadQuemadores);
            sb.AppendLine("Contiene horno: " + this.tieneHorno);
            sb.AppendLine("Tipo De Uso: " + this.etipoDeUso);
            sb.AppendLine("Tipo De Conexión: " + this.etipoDeConexion);

            return sb.ToString();
        }

        // TODO: podrían ser virtuales para horno y sino sobre cargados.
        public void calentar() { }
        public void cocer() { }

    }
}
