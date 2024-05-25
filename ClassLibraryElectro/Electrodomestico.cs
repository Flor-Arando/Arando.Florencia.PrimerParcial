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
            set
            {
                if (value > 0)
                {
                    this.precio = value;
                }
                
            }
        }
        public int Potencia
        {
            get { return this.potencia; }
            set
            {
                if ((value > 0) && (value < 5000))
                {
                    this.potencia = value;
                }             
            } 
        }
        public double Capacidad
        {
            get { return this.capacidad; }
            set
            {
                if ((value > 0) && (value < 2000))
                {
                    this.capacidad = value;
                }               
            }
        }
        public Electrodomestico() { }

        public Electrodomestico(string nombre)
        {
            this.nombre = nombre;           
        }
        public Electrodomestico(string nombre, double precio, int potencia, double capacidad) : this(nombre)
        {
            this.precio = precio;
            this.potencia = potencia;
            this.capacidad = capacidad;
        }      
        public virtual string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Nombre:" + this.nombre);
            sb.AppendLine($"Precio: {this.precio} $");
            sb.AppendLine($"Potencia: {this.potencia} Watts");
            sb.AppendLine($"Capacidad: {this.capacidad} Litros");
           
            return sb.ToString();
        }
        public override string ToString()
        {
            return $"{this.nombre} - {this.precio} $";
        }

        /// <summary>
        /// Método abstracto que debe ser implementado por todas las clases derivadas.
        /// </summary>
        public abstract string Operar();

        // validamos si está en la colección con ==:
        public static bool operator ==(Electrodomestico electrodomesticoA, Electrodomestico electrodomesticoB)
        {
            return electrodomesticoA.Equals(electrodomesticoB); 
        }

        public override bool Equals(object obj)
        {
            Electrodomestico electrodomestico = obj as Electrodomestico;
            return electrodomestico is not null && this.nombre  == electrodomestico.nombre;
        }
        public static bool operator !=(Electrodomestico electrodomesticoA, Electrodomestico electrodomesticoB)
        {
            return !(electrodomesticoA == electrodomesticoB);
        }



    }
}
