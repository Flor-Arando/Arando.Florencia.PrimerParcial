using Entidades;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;


namespace Entidades
{
    /// <summary>
    /// Clase base abstracta Electrodoméstico. Se utiliza XmlInclude para trabajar con instancias derivadas bajo una referencia de clase base.
    /// </summary>
    [XmlInclude(typeof(Horno))]
    [XmlInclude(typeof(Tostadora))]
    [XmlInclude(typeof(Cocina))]  
    [XmlInclude(typeof(HeladeraConFreezer))]
    [XmlInclude(typeof(Microondas))]
    [XmlInclude(typeof(Heladera))]
    [XmlInclude(typeof(Licuadora))]

    public abstract class Electrodomestico : IElectrodomestico
    {   
        private int id;
        private string tipo;
        private string nombre;
        private double precio;
        private int potencia;
        private double capacidad;

        public int Id
        {
            get { return this.id; }
            set { this.id = value; }
        }
        public string Tipo
        {
            get { return tipo; }
            set { this.tipo = value; }
        }      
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

        /// <summary>
        /// Constructor a elección: necesario que este vacío para serializar / deserializar XML.
        /// </summary>
        public Electrodomestico() { }

        /// <summary>
        /// Constructor que recibe un parámetro menos (sin capacidad).
        /// </summary>
        /// <param name="id">Identificador del electrodoméstico</param>
        /// <param name="tipo">Tipo del electrodoméstico</param>
        /// <param name="nombre">Nombre del electrodoméstico</param>
        /// <param name="precio">Precio del electrodoméstico</param>
        /// <param name="potencia">Potencia del electrodoméstico</param>
        public Electrodomestico(int id, string tipo, string nombre, double precio, int potencia)
        {
            this.Id = id;
            this.tipo = tipo;
            this.nombre = nombre;
            this.precio = precio;
            this.potencia = potencia;
        }

        /// <summary>
        /// Constructor que recibe tantos parámetros como atributos tenga la clase.
        /// </summary>
        ///  /// <param name="id">Identificador del electrodoméstico</param>
        /// <param name="tipo">Tipo del electrodoméstico</param>
        /// <param name="nombre">Nombre del electrodoméstico</param>
        /// <param name="precio">Precio del electrodoméstico</param>
        /// <param name="potencia">Potencia del electrodoméstico</param>
        /// <param name="capacidad">Capacidad del electrodoméstico</param>
        public Electrodomestico(int id, string tipo, string nombre, double precio, int potencia, double capacidad) : this(id, tipo,nombre, precio, potencia)
        {           
            this.capacidad = capacidad;
        }

        /// <summary>
        /// Devuelve una cadena de caracteres que representa el objeto actual con los atributos correspondientes.
        /// </summary>
        /// <returns>Una cadena de texto que contiene la información del electrodoméstico.</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            
            sb.AppendLine($"Nombreo: {this.nombre}");
            sb.AppendLine($"Precio: {this.precio} $");
            sb.AppendLine($"Potencia: {this.potencia} Watts.");
            sb.AppendLine($"Capacidad: {this.capacidad} Litros.");
            sb.AppendLine($"Tipo de electrodoméstico: {this.Tipo}");

            return sb.ToString();           
        }

        /// <summary>
        /// Método abstracto que debe ser implementado por todas las clases derivadas. Define la funcionalidad específica del electrodoméstico.
        /// </summary>
        public abstract string Funcionalidad();

        /// <summary>
        /// Proporciona una descripción del electrodoméstico.
        /// </summary>
        /// <returns>Una cadena de texto que describe el electrodoméstico.</returns>
        public virtual string Descripcion()
        {
            return "Descripción del electrodoméstico";
        }

        /// <summary>
        /// Compara dos objetos para determinar si son iguales.
        /// </summary>
        /// <param name="electrodomesticoA">El primer objeto a comparar.</param>
        /// <param name="electrodomesticoB">El segundo objeto a comparar.</param>
        /// <returns> True si los objetos son iguales de lo contrario False.</returns>
        public static bool operator ==(Electrodomestico electrodomesticoA, Electrodomestico electrodomesticoB)
        {
            return electrodomesticoA.Equals(electrodomesticoB); 
        }

        /// <summary>
        /// Compara dos objetos para determinar si son diferentes.
        /// </summary>
        /// <param name="electrodomesticoA">El primer objeto a comparar.</param>
        /// <param name="electrodomesticoB">El segundo objeto a comparar.</param>
        /// <returns>True si los objetos son diferentes de lo contrario False.</returns>
        public static bool operator !=(Electrodomestico electrodomesticoA, Electrodomestico electrodomesticoB)
        {
            return !(electrodomesticoA == electrodomesticoB);
        }

        /// <summary>
        /// Determina si el objeto especificado es igual al objeto actual para saber si son iguales por los atributos de la clase base.
        /// </summary>
        /// <param name="electro">El objeto a comparar con el objeto actual.</param>
        /// <returns>True si el objeto especificado es igual al objeto actual de lo contrario False</returns>
        public virtual bool Equals(Electrodomestico electro)
        {
            return electro is not null && this.nombre == electro.nombre && this.precio == electro.precio
                                      && this.potencia == electro.potencia && this.capacidad == electro.capacidad;
        }

        /// <summary>
        /// Convierte explícitamente el electrodoméstico a string. Para este caso, con el fin de ser mostrado como parte del título para cada objeto en formularioDetalles.
        /// </summary>
        /// <param name="electro">El electrodoméstico como un string.</param>
        public static explicit operator string(Electrodomestico electro)
        {
            return electro.Nombre;
        }

        // IMPLEMENTACIÓN DE INTERFACES
        public virtual string ModoEncendido()
        {
            return "Encendido Manual/Electrónico";
        }
        public virtual string ModoApagado()
        {
            return "Apagado Manual/Electrónico";
        }
    }
}
