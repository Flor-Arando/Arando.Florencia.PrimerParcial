using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Xml.Serialization;
using System.Runtime.CompilerServices;

namespace Entidades
{
    public class FileManager
    {
        public string path;

        public FileManager() {}
        public FileManager(string path)
        {         
            this.path = path;           
        }

        /// <summary>
        /// Método para desearilizar el archivo Json de usuarios que esta incluido en el proyecto. 
        /// </summary>
        /// <returns>Retorna una nueva lista de usuarios</returns>
        public List<UserLogin> DeserializarJSON()
        {
            string filePath = "MOCK_DATA.json";
            List<UserLogin> listaUsuarios = new List<UserLogin>();
            using (StreamReader streamReader = new StreamReader(filePath))
            {
                string usuariosJson = streamReader.ReadToEnd();
                Debug.WriteLine($"UJ:{usuariosJson}");
                listaUsuarios = JsonSerializer.Deserialize<List<UserLogin>>(usuariosJson);
            }
            return listaUsuarios;
        }

        /// <summary>
        /// Método para serializar la lista de electrodomésticos en archivo XML.
        /// </summary>
        /// <param name="electros"></param>
        /// <exception cref="Exception"></exception>
        public void EscribirLista(List<Electrodomestico> electros)
        {           
            using (StreamWriter sw = new StreamWriter(this.path))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Electrodomestico>));
                xmlSerializer.Serialize(sw, electros);
            }          
        }

        /// <summary>
        /// Método para deserializar la lista de electrodomésticos en archivo XML.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<Electrodomestico> LeerLista()
        {          
            List<Electrodomestico> lista = null;
               
            using (StreamReader sr = new StreamReader(this.path))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Electrodomestico>));
                lista = (List<Electrodomestico>)xmlSerializer.Deserialize(sr);
            }
            return lista;           
        }

        /// <summary>
        /// Creación de un archivo usuarios.log que agrega la información de los usuarios que accedieron a la aplicación.
        /// </summary>
        /// <param name="apellido"></param>
        /// <param name="nombre"></param>
        /// <param name="legajo"></param>
        /// <param name="correo"></param>
        /// <param name="perfil"></param>
        /// <returns></returns>
        public string Log(string apellido, string nombre, int legajo, string correo, string perfil)
        {           
            string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuarios.log.txt");

            string info = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {apellido} - {nombre} - {legajo} - {correo} - {perfil}";

            // Escribe el mensaje de log en el archivo
            File.AppendAllText(logFilePath, info + Environment.NewLine);

            return info;
        }

    }
}
