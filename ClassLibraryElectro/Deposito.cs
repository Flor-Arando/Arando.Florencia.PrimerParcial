//using ClassLibraryElectro;
using Entidades;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Clase contenedora llamada Deposito.
    /// </summary>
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
        /// Evento que se dispara cuando se supera la capacidad
        /// </summary>
        public event EventHandler CapacidadSuperada;

        /// <summary>
        /// Evento que se dispara cuando esta repetido
        /// </summary>
        public event EventHandler EstaEnDeposito;

        // Implementación sobre Delegados y eventos para FrmElectroCRUD
        public delegate void ElectrodomesticoEventHandler(Electrodomestico electrodomestico);
        public event ElectrodomesticoEventHandler ElectrodomesticoAgregado;
        public event ElectrodomesticoEventHandler ElectrodomesticoEliminado;

        /// <summary>
        /// Sobrecarga de operador de adicion verificando a través de la igualdad si está incluido o no.
        /// </summary>
        /// <param name="deposito"></param>
        /// <param name="electrodomestico"></param>
        /// <returns></returns>
        public static Deposito operator +(Deposito deposito, Electrodomestico electrodomestico)
        {
            bool esta = false;

            if (deposito.electrodomesticos.Count >= deposito.capacidad)
            {
                // Disparar el evento CapacidadSuperada
                deposito.CapacidadSuperada?.Invoke(deposito, EventArgs.Empty);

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
            if (!esta)
            {
                deposito.electrodomesticos.Add(electrodomestico);
                deposito.ElectrodomesticoAgregado?.Invoke(electrodomestico);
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
                    deposito.ElectrodomesticoEliminado?.Invoke(electrodomestico);
                    break;
                }
            }

            return deposito;
        }

        /// <summary>
        /// Método que ordenada los precios de una lista de menor a mayor o viceversa.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>
        public List<Electrodomestico> OrdenarPorPrecio(bool ascendente)
        {
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();
            if (ascendente)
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
            Debug.WriteLine(listaOrdenada);
            return listaOrdenada;
        }

        /// <summary>
        /// Método que ordenada los nombres de una lista por ordén alfabético de forma ascendente o descendente.
        /// </summary>
        /// <param name="lista"></param>
        /// <returns></returns>

        public List<Electrodomestico> OrdenarPorNombre(bool ascendente)
        {
            /*
            List<Electrodomestico> listaOrdenada = new List<Electrodomestico>();

            if (ascendente)
            {
                this.electrodomesticos.Sort((x, y) => x.Nombre.CompareTo(y.Nombre));
                Debug.WriteLine($" vengo de true: {this.electrodomesticos}");
            }
            else
            {
                this.electrodomesticos.Sort((x, y) => y.Nombre.CompareTo(x.Nombre));
            }

            foreach (Electrodomestico e in electrodomesticos)
            {
                listaOrdenada.Add(e);
            }
            Debug.WriteLine($" vengo de entidadessss: { listaOrdenada}");
            return listaOrdenada;*/
            if (ascendente)
            {
                this.electrodomesticos.Sort((x, y) => x.Nombre.CompareTo(y.Nombre));
                Debug.WriteLine($" vengo de true: {this.electrodomesticos}");
            }
            else
            {
                this.electrodomesticos.Sort((x, y) => y.Nombre.CompareTo(x.Nombre));
                Debug.WriteLine($" vengo de false: {this.electrodomesticos}");
            }

            return (this.electrodomesticos);
        }
    
    
        
        /// <summary>
        /// Sobrecarga de operador de igualdad.
        /// </summary>
        /// <param name="deposito">Objeto de tipo deposito.</param>
        /// <param name="electrodomestico">Objeto de tipo electrodoméstico.</param>
        /// <returns>True si el electrodomestico se encuentra en el deposito de lo contrario false.</returns>
        public static bool operator ==(Deposito deposito, Electrodomestico electrodomestico)
        {
            bool esta = false;
            foreach (Electrodomestico e in deposito.electrodomesticos)
            {
                if (e == electrodomestico)
                {
                    // Disparar el evento EstaEnDeposito
                    deposito.EstaEnDeposito?.Invoke(deposito, EventArgs.Empty);

                    esta = true; 
                    break;
                }          
            }
            return esta;
        }

        /// <summary>
        /// Sobrecarga de operador de desigualdad.
        /// </summary>
        /// <param name="deposito">Objeto de tipo deposito.</param>
        /// <param name="electrodomestico">Objeto de tipo electrodoméstico.</param>
        /// <returns>True si el electrodomestico no se encuentra en el deposito de lo contrario false.</returns>
        public static bool operator !=(Deposito deposito, Electrodomestico electrodomestico)
        {
             return !(deposito == electrodomestico);
        }
    }
}

