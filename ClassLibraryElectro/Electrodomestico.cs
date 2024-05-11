using System.Text;

namespace ClassLibraryElectro
{
    public class Electrodomestico
    {
        public string nombre;
        public double precio;
        public int potencia;
        public double capacidad;
        public int nivel;

        public Electrodomestico() { }

        public Electrodomestico(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }
        public Electrodomestico(string nombre, double precio, int potencia, double capacidad) : this(nombre, precio)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.potencia = potencia;
            this.capacidad = capacidad;
        }
        public Electrodomestico(string nombre, double precio, int potencia, double capacidad, int nivel) : this(nombre, precio, potencia, capacidad)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.potencia = potencia;
            this.capacidad = capacidad;
            this.nivel = nivel;
        }
        public string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Nombre:" + this.nombre);
            sb.AppendLine("Precio:" + this.precio);
            sb.AppendLine("Potencia:" + this.potencia);
            sb.AppendLine("Capacidad:" + this.capacidad);
            sb.AppendLine("Nivel:" + this.nivel);

            return sb.ToString();
        }
    }
}
