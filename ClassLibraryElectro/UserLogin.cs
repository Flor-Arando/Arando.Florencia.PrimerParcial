using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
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
        /*
        public override string ToString()
        {
            return $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {this.apellido} - {this.nombre} - {this.legajo} - {this.correo} - {this.perfil}";
        }*/

        // Sobrecargas que se validan por correo y clave del usuario ingresado
        public static bool operator ==(UserLogin usuarioA, UserLogin usuarioB)
        {
            return (usuarioA.correo == usuarioB.correo) && (usuarioA.clave == usuarioB.clave);
        }

        public static bool operator !=(UserLogin usuarioA, UserLogin usuarioB)
        {
            return (usuarioA.correo != usuarioB.correo) || (usuarioA.clave != usuarioB.clave);
        }

       
           

    }

}
