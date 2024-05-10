using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryElectro
{
    public class UserLogin
    {
        public string apellido { get; set; }
        public string nombre { get; set; }
        public int legajo { get; set; }
        public string correo { get; set; }
        public string clave { get; set; }
        public string perfil { get; set; }

        public UserLogin() { }
        public UserLogin(string apellido, string nombre, int legajo, string correo, string clave, string perfil)
        {
            this.apellido = apellido;
            this.nombre = nombre;
            this.legajo = legajo;
            this.correo = correo;
            this.clave = clave;
            this.perfil = perfil;
        }

        public string Mostrar()
        {
            return $"{this.apellido} - {this.nombre} - {this.legajo} - {this.correo}- {this.clave} - {this.perfil}";
        }
        
     
        public static bool operator ==(UserLogin person1, string value)
        {

            // Compara
            return person1.correo == value;
        }
      
        public static bool operator !=(UserLogin person1, string value)
        {
            return !(person1 == value);
        }
      
    }
    
}
