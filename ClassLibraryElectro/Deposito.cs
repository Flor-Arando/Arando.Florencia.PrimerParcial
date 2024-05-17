using ClassLibraryElectro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Deposito
    {
        private List<Electrodomestico> electrodomesticos;
        private int capacidad;

        public Deposito()
        {
            this.electrodomesticos = new List<Electrodomestico>();
            this.capacidad = 5;                 
        }
        public Deposito(int capacidad) : this()
        {
            this.capacidad = capacidad;
        }

        // adicion:---------------------------
        public static Deposito operator +(Deposito d, Electrodomestico e)
        {
       
            if (d.electrodomesticos.Count < d.capacidad) 
            {               
                //for (int i = 0; i < d.electrodomesticos.Count; i++)               
                if (d != e)
                {
                    // d.electrodomesticos[i] = e;
                    d.electrodomesticos.Add(e);               
                }                              
            }
            else
            {
                Console.WriteLine("¡No se puede agregar más.!\n");
            }
            return d;
        }

        // validamos si está en la colección:
        public static bool operator ==(Deposito d, Electrodomestico e)
        {
            bool estaRepetido = false;
      
            foreach (Electrodomestico item in d.electrodomesticos)
            {
                if (item == e)
                {
                    estaRepetido = true;
                    Console.WriteLine("Está repetido");
                    break;
                }
            }
            return estaRepetido;
        }

        //-----------------------------------

        public static bool operator !=(Deposito d, Electrodomestico e)
        {
            return !(d == e);
        }
        public string MostrarEscuela() // chequea el objeto
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Cantidad de prod: " + this.electrodomesticos.Count);        

            foreach (Electrodomestico item in this.electrodomesticos)
            {
                if (item is Cocina)
                    sb.AppendLine(((Cocina)item).Mostrar());
                
                if (item is Horno)
                    sb.AppendLine(((Horno)item).Mostrar());

                if (item is Heladera)
                    sb.AppendLine(((Heladera)item).Mostrar());

                if (item is HeladeraConFreezer)
                    sb.AppendLine(((HeladeraConFreezer)item).Mostrar());

                if (item is Licuadora)
                    sb.AppendLine(((Licuadora)item).Mostrar());
               
                if (item is Tostadora)
                    sb.AppendLine(((Tostadora)item).Mostrar());

                if (item is Microondas)
                    sb.AppendLine(((Microondas)item).Mostrar());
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
