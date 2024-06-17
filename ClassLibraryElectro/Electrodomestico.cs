using Entidades;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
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
        // Es necesario que este vacío para serializar / deserializar
        public Electrodomestico() { }

        // Otra sobrecarga a MI ELECCIÓN que reciba dos parámetro menos (sin potencia ni capacidad).
        public Electrodomestico(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio; // Precio = 0.0; Precio predeterminado?
        }

        // Otra sobrecarga que reciba un parámetro menos (sin capacidad).
        public Electrodomestico(string nombre, double precio, int potencia) : this(nombre, precio)
        {          
            this.potencia = potencia;          
        }

        // Constructor que recibe tantos parámetros como atributos tenga la clase.
        public Electrodomestico(string nombre, double precio, int potencia, double capacidad) : this(nombre, precio, potencia)
        {           
            this.capacidad = capacidad;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Nombre: {this.nombre}");
            sb.AppendLine($"Precio: {this.precio} $");
            sb.AppendLine($"Potencia: {this.potencia} Watts.");
            sb.AppendLine($"Capacidad: {this.capacidad} Litros.\n");
           
            return sb.ToString();           
        }

        /// <summary>
        /// Método abstracto que debe ser implementado por todas las clases derivadas.
        /// </summary>
        public abstract string Funcionalidad();

        public virtual string Descripcion()
        {
            return "Descripción del electrodoméstico";
        }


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
        /// Compara la instancia de dos electrodomésticos para saber si son iguales por los atributos de la clase base.
        /// </summary>
        /// <param name="electro">El objeto a comparar con el objeto actual.</param>
        /// <returns>retorna un booleano</returns>
        public virtual bool Equals(Electrodomestico electro)
        {
            return electro is not null && this.nombre == electro.nombre && this.precio == electro.precio
                                      && this.potencia == electro.potencia && this.capacidad == electro.capacidad;
        }
        
    }
}
