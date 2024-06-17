using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Entidades
{
    public class UserLogin
    {
        public string apellido {  get; set; }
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

        /// <summary>
        /// Sobrecargas que se validan por correo y clave del usuario ingresado
        /// </summary>
        /// <param name="usuarioA"></param>
        /// <param name="usuarioB"></param>
        /// <returns></returns>
        public static bool operator ==(UserLogin usuarioA, UserLogin usuarioB)
        {
            return (usuarioA.correo == usuarioB.correo && usuarioA.clave == usuarioB.clave);
        }

        public static bool operator !=(UserLogin usuarioA, UserLogin usuarioB)
        {
            return !(usuarioA.correo == usuarioB.correo && usuarioA.clave == usuarioB.clave);
        }
    }

}
