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
        private EtipoDeUso etipoDeUso { get; set; }
        private EtipoDeConexion etipoDeConexion { get; set; }

        /*
        protected List<Electrodomestico> electrodomesticos;

        public List<Electrodomestico> Electrodomesticos
        {
            get { return this.electrodomesticos;}
        }*/
       
        public EtipoDeUso EtipoDeUso
        {
            get { return this.etipoDeUso; }
            
            
        }

        public EtipoDeConexion EtipoDeConexion
        {
            get { return this.etipoDeConexion; }
            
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
            sb.Append(Prender(this.etipoDeConexion));
           
            return sb.ToString();
        }

        // TODO: podrían ser virtuales para horno y sino sobre cargados.
        public void calentar() { }

        public string Prender(EtipoDeConexion etipoDeConexion) 
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Este producto prende solamente \n utilizando {etipoDeConexion}.");            
            return sb.ToString();
        }

        

        // para el xml
        public override string ToString()
        {
            return $"{base.ToString()}";
        }

        /// <summary>
        /// Implementación del método abstracto operar().
        /// </summary>
        /// <returns></returns>
        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"Este producto {this.Nombre} tiene un valor de {this.Precio} con una potencia de {this.Potencia}" +
                $" Watts con capacidad máxima son {this.Capacidad} Lts y para uso {this.etipoDeUso}.");    

            return sb.ToString();
        }

    }
}
