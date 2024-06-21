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
    /// <summary>
    /// Clase administrradora de archivos para manejar archivos XML JSON y TXT.
    /// </summary>
    public class FileManager
    {
        public string path;

        public FileManager() {}
        public FileManager(string path)
        {         
            this.path = path;           
        }

        /// <summary>
        /// Método para desearilizar el archivo json de usuarios que esta incluido en el proyecto. 
        /// </summary>
        /// <returns>Retorna una nueva lista de usuarios</returns>
        public List<UserLogin> DeserializarJSON()
        {
            string filePath = "MOCK_DATA.json";
            List<UserLogin> listaUsuarios = new List<UserLogin>();
            try
            {
                using (StreamReader streamReader = new StreamReader(filePath))
                {
                    string usuariosJson = streamReader.ReadToEnd();
                    listaUsuarios = JsonSerializer.Deserialize<List<UserLogin>>(usuariosJson);
                }
            }
            catch (FileNotFoundException ex)
            {
                Debug.WriteLine($"El archivo {filePath} no fue encontrado: {ex.Message}");
                throw;
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"Ocurrió un error al leer el archivo {filePath}: {ex.Message}");
                throw;
            }
            catch (JsonException ex)
            {
                Debug.WriteLine($"Error al deserializar el JSON: {ex.Message}");
                throw;
            }
            return listaUsuarios;
        }

        /// <summary>
        /// Método para serializar la lista de electrodomésticos en archivo XML.
        /// </summary>
        /// <param name="electros"></param>
        /// <exception cref="Exception"></exception>
        public void SerializarListaXML(List<Electrodomestico> electros)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(this.path))
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Electrodomestico>));
                    xmlSerializer.Serialize(sw, electros);
                }
            }
            catch (Exception ex)
            {
                throw new ConfigManager("Error al serializar la lista de electrodomésticos en archivo XML.", ex);
            }
                     
        }

        /// <summary>
        /// Método para deserializar la lista de electrodomésticos en archivo XML.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<Electrodomestico> DeserializarListaXML()
        {          
            List<Electrodomestico> lista;

            try
            {
                using (StreamReader sr = new StreamReader(this.path))
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Electrodomestico>));
                    lista = (List<Electrodomestico>)xmlSerializer.Deserialize(sr);
                }
            }
            catch (Exception ex)
            {
                throw new ConfigManager("Error al deserializar la lista de electrodomésticos desde el archivo XML.", ex);
            }
            return lista;
        }

        /// <summary>
        /// Creación de un archivo usuarios.log que agrega la información de los usuarios que accedieron a la aplicación.
        /// </summary>
        /// <param name="apellido">apellido del ususrio ingresado.</param>
        /// <param name="nombre">nombre del ususrio ingresado.</param>
        /// <param name="legajo">legajo del ususrio ingresado.</param>
        /// <param name="correo">correo del ususrio ingresado.</param>
        /// <param name="perfil">perfil del ususrio ingresado.</param>
        /// <returns>información con los datos del usario en el hoario actual.</returns>
        public string Log(string apellido, string nombre, int legajo, string correo, string perfil)
        {           
            string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuarios.log.txt");
            string info = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {apellido} - {nombre} - {legajo} - {correo} - {perfil}";
          
            File.AppendAllText(logFilePath, info + Environment.NewLine); // Escribe el mensaje de log en el archivo

            return info;
        }
    }
}
