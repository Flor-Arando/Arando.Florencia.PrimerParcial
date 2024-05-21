using Entidades;
using System.Text;
using System.Xml.Serialization;



namespace Entidades //  ClassLibraryElectro
{
    //lo incluyo para trabajar con instancias derivadas bajo una referencia de clase base.
    [XmlInclude(typeof(Cocina))]
    [XmlInclude(typeof(Horno))]
    public abstract class Electrodomestico
    {
        public string nombre;
        public double precio;
        public int potencia;
        public double capacidad;

        public string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }
        public double Precio
        {
            get { return this.precio; }
            set { this.precio = value; }
        }
        public int Potencia
        {
            get { return this.potencia; }
            set { this.potencia = value; } 
        }
        public double Capacidad
        {
            get { return this.capacidad; }
            set { this.capacidad = value; }
        }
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
        public override string ToString()
        {
            return $"{this.nombre} - {this.precio} - {this.potencia}- {this.capacidad}";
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
