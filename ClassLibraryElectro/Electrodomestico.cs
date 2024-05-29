using Entidades;
using System.Text;
using System.Xml.Serialization;


namespace Entidades
{
    /// <summary>
    /// Se incluye para trabajar con instancias derivadas bajo una referencia de clase base.
    /// </summary>
    [XmlInclude(typeof(Horno))]
    [XmlInclude(typeof(Tostadora))]
    [XmlInclude(typeof(Cocina))]  
    [XmlInclude(typeof(HeladeraConFreezer))]
    [XmlInclude(typeof(Microondas))]
    [XmlInclude(typeof(Heladera))]
    [XmlInclude(typeof(Licuadora))]
    public abstract class Electrodomestico
    {
        private string nombre;
        private double precio;
        private int potencia;
        private double capacidad;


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
                if (value > 0)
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
                if (value > 0)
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

            sb.AppendLine($"Nombre: {this.nombre}");
            sb.AppendLine($"Precio: {this.precio} $");
            sb.AppendLine($"Potencia: {this.potencia} Watts.");
            sb.AppendLine($"Capacidad: {this.capacidad} Litros. \n");
           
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

      
        /// <summary>
        /// Sobrecarga de operador de igualdad validando si está en la colección o no.
        /// </summary>
        /// <param name="electrodomesticoA"></param>
        /// <param name="electrodomesticoB"></param>
        /// <returns></returns>
        public static bool operator ==(Electrodomestico electrodomesticoA, Electrodomestico electrodomesticoB)
        {
            return electrodomesticoA.Equals(electrodomesticoB); 
        }      
        public static bool operator !=(Electrodomestico electrodomesticoA, Electrodomestico electrodomesticoB)
        {
            return !(electrodomesticoA == electrodomesticoB);
        }
        /// <summary>
        /// Compara la instancia de dos objetos para saber si son iguales 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            Electrodomestico electrodomestico = obj as Electrodomestico;
            return electrodomestico is not null && this.nombre == electrodomestico.nombre;
        }
    }
}
