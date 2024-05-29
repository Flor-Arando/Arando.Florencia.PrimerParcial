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

        public List<Electrodomestico> Electrodomesticos
        {
            get { return this.electrodomesticos; }
            set { this.electrodomesticos = value; }
        }
        public int Capacidad
        {
            get { return this.capacidad; }
            set { this.capacidad = value; }

        }   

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
                Console.WriteLine("¡No se puede agregar más.!\n");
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
            deposito.electrodomesticos.Remove(electrodomestico);

            return deposito;
        }

        
        public string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Cantidad de productos: " + this.electrodomesticos.Count);        

            foreach (Electrodomestico item in this.electrodomesticos)
            {
                sb.AppendLine(item.Mostrar());
            }
            return sb.ToString();
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        /// <summary>
        /// Método que ordenada los precios de una lista de menor a mayor.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>
        public List<Electrodomestico> OrdenarPorMenorPrecio(List<Electrodomestico> lista)
        {
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();

            lista.Sort((x, y) => x.Precio.CompareTo(y.Precio));

            foreach (var objeto in lista)
            {
                listaOrdenada.Add(objeto);
            }
            return listaOrdenada;
        }

        /// <summary>
        /// Método que ordenada los nombres de una lista por ordén alfabético.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>
        public List<Electrodomestico> OrdenarPorNombreAsc(List<Electrodomestico> lista)
        {
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();           

            lista.Sort((x, y) => x.Nombre.CompareTo(y.Nombre));
       
            foreach (var objeto in lista)
            {
                listaOrdenada.Add(objeto);
            }
            return listaOrdenada;
        }

        /// <summary>
        /// Método que ordenada los nombres de una lista en forma descendente.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>
        public List<Electrodomestico> OrdenarPorNombreDesc(List<Electrodomestico> lista)
        {           
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();

            lista.Sort((x, y) => y.Nombre.CompareTo(x.Nombre));

            foreach (var objeto in lista)
            {
                listaOrdenada.Add(objeto);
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


    }
}
