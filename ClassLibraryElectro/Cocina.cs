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
            sb.AppendLine(Cocinar() + "\n");
           
            return sb.ToString();
        }
        public virtual string Cocinar() 
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Funcionalidad: prender solamente utilizando la conexión a {this.etipoDeConexion}.\n ");            
            return sb.ToString();
        }


        
        /// <summary>
        /// Implementación del método abstracto operar().
        /// </summary>
        /// <returns></returns>
        public override string Operar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Descripción:");
            sb.Append($"Este electrodoméstico de tipo {this.Nombre} tiene un valor de {this.Precio} $. Con una potencia de {this.Potencia}" +
                $" Watts, con capacidad máxima de {this.Capacidad} Lts. Y solo para uso de tipo {this.etipoDeUso}.\n");    

            return sb.ToString();
        }


        public override string ToString()
        {
            return $"{base.ToString()}";
        }

    }
}
