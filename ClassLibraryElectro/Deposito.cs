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

        /*
        public Deposito()
        {
            this.electrodomesticos = new List<Electrodomestico>();
            this.capacidad = 5;                 
        }*/
        public Deposito(int capacidad)
        {
            this.electrodomesticos = new List<Electrodomestico>();
            this.capacidad = capacidad;
        }

      


        // adicion:---------------------------
        public static Deposito operator +(Deposito deposito, Electrodomestico electrodomestico)
        {
            bool esta = false;          
            if (deposito.electrodomesticos.Count < deposito.capacidad) 
            {              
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
            }
            else
            {
                Console.WriteLine("¡No se puede agregar más.!\n");
            }
            return deposito;
        }

        //sustración----------------------------------------
        public static Deposito operator -(Deposito deposito, Electrodomestico electrodomestico)
        {
            deposito.electrodomesticos.Remove(electrodomestico);

            return deposito;
        }

        // validamos si está en la colección con ==:
        public static bool operator ==(Deposito deposito, Electrodomestico electrodomestico)
        {
            bool repetido = false;
      
            foreach (Electrodomestico item in deposito.electrodomesticos)
            {
                if (item == electrodomestico)
                {
                    repetido = true;
                    Console.WriteLine("Está repetido");
                    break;
                }
            }
            return repetido;
        }
        
        public static bool operator !=(Deposito deposito, Electrodomestico electrodomestico)
        {
            return !(deposito == electrodomestico);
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

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        
    }
}
