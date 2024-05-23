//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Cocina : Electrodomestico
    {
        // private int cantidadQuemadores { get; set; }
        //  private bool tieneHorno { get; set; }
        private EtipoDeUso etipoDeUso { get; set; }
        private EtipoDeConexion etipoDeConexion { get; set; }

        
        protected List<Electrodomestico> electrodomesticos;

        public List<Electrodomestico> Electrodomesticos
        {
            get { return this.electrodomesticos;}
        }
       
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

        public Cocina(string nombre, double precio, int potencia, double capacidad, EtipoDeUso etipoDeUso, EtipoDeConexion etipoDeConexion):base(nombre, precio, potencia, capacidad)
        {
        
            this.etipoDeUso = etipoDeUso;
            this.etipoDeConexion = etipoDeConexion;
        }

        public override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Tipo De Uso: " + this.etipoDeUso);
            sb.AppendLine("Tipo De Conexión: " + this.etipoDeConexion);

            return sb.ToString();
        }

        // TODO: podrían ser virtuales para horno y sino sobre cargados.
        public void calentar() { }
        public void cocer() { }


        // para el xml
        public override string ToString()
        {
            return $"Cocina: {base.ToString()}";
        }
    }
}
