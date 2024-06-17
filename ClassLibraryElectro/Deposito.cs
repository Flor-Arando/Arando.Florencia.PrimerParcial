//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Deposito
    {
        public List<Electrodomestico> electrodomesticos { get; set; }

        public int capacidad { get; set; }

        public Deposito() { }

        public Deposito(int capacidad)
        {
            this.electrodomesticos = new List<Electrodomestico>();
            this.capacidad = capacidad;
        }

        /// <summary>
        /// Sobrecarga de operador de adicion verificando a través de la igualdad si está incluido o no.
        /// </summary>
        /// <param name="deposito"></param>
        /// <param name="electrodomestico"></param>
        /// <returns></returns>
        public static Deposito operator +(Deposito deposito, Electrodomestico electrodomestico)
        {
            bool esta = false;        

            if (deposito.electrodomesticos.Count == deposito.capacidad)
            {                
                return deposito;
            }
            
            foreach (Electrodomestico item in deposito.electrodomesticos)
            {                  
                if (item == electrodomestico)
                {
                    esta = true;                    
                    break;                        
                }
            }           
            if(!esta)
            {
                deposito.electrodomesticos.Add(electrodomestico);
            }

            return deposito;
        }

        /// <summary>
        /// Sobrecarga de operador de sustración.
        /// </summary>
        /// <param name="deposito"></param>
        /// <param name="electrodomestico"></param>
        /// <returns></returns>
        public static Deposito operator -(Deposito deposito, Electrodomestico electrodomestico)
        {
            foreach (Electrodomestico item in deposito.electrodomesticos)
            {
                if (item == electrodomestico)
                {
                    deposito.electrodomesticos.Remove(electrodomestico);
                    break;
                }
            }

            return deposito;
        }
        
        public string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Cantidad de productos: " + this.electrodomesticos.Count);        

            foreach (Electrodomestico item in this.electrodomesticos)
            {
                sb.AppendLine(item.ToString());
            }
            return sb.ToString();
        }

        /// <summary>
        /// Método que ordenada los precios de una lista de menor a mayor o viceversa.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>
        public List<Electrodomestico> OrdenarPorPrecio(bool ascendente)
        {
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();
            if(ascendente)
            {
                this.electrodomesticos.Sort((x, y) => x.Precio.CompareTo(y.Precio));
            }
            else
            {
                this.electrodomesticos.Sort((x, y) => y.Precio.CompareTo(x.Precio));
            }
            
            foreach (Electrodomestico objeto in this.electrodomesticos)
            {
                listaOrdenada.Add(objeto);
            }
            return listaOrdenada;
        }

        /// <summary>
        /// Método que ordenada los nombres de una lista por ordén alfabético de forma ascendente o descendente.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>

        public List<Electrodomestico> OrdenarPorNombre(bool ascendente)
        {
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();
            if (ascendente)
            {
                this.electrodomesticos.Sort((x, y) => x.Nombre.CompareTo(y.Nombre));               
            }
            else
            {
                this.electrodomesticos.Sort((x, y) => y.Nombre.CompareTo(x.Nombre));
            }
            foreach (Electrodomestico e in this.electrodomesticos)
            {
                listaOrdenada.Add(e);
            }

            return listaOrdenada;
        }

        /// <summary>
        /// Sobrecarga del operador implícito para convertir Deposito a int.
        /// </summary>
        /// <param name="deposito"></param>
        public static implicit operator int(Deposito deposito)
        {
            return deposito.capacidad;
        }

        
        public static bool operator ==(Deposito deposito, Electrodomestico electrodomestico)
        {
            bool esta = false;
            foreach (Electrodomestico e in deposito.electrodomesticos)
            {
                if (e == electrodomestico)
                {
                    esta = true; 
                    break;
                }          
            }
            return esta;
        }

        public static bool operator !=(Deposito deposito, Electrodomestico electrodomestico)
        {
             return !(deposito == electrodomestico);
        }
    }
}
