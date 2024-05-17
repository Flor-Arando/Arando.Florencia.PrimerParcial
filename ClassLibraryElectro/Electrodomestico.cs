using System.Text;

namespace ClassLibraryElectro
{
    public abstract class Electrodomestico
    {
        public string nombre;
        public double precio;
        public int potencia;
        public double capacidad;

        public Electrodomestico() { }

        public Electrodomestico(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }
        public Electrodomestico(string nombre, double precio, int potencia, double capacidad) : this(nombre, precio)
        {
            this.potencia = potencia;
            this.capacidad = capacidad;
        }      
        public virtual string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Nombre:" + this.nombre);
            sb.AppendLine("Precio:" + this.precio);
            sb.AppendLine("Potencia:" + this.potencia);
            sb.AppendLine("Capacidad:" + this.capacidad);
           
            return sb.ToString();
        }

        // TODO: 2 métodos abstractos y 2 virutales.  
        /* 
        public void Encender() // ej: nombreProd enciende utilizando electricidad, nombreProd prende utilizando gas.  
        {           
        }

        public void Apagar()
        {

        }*/
    }
}
