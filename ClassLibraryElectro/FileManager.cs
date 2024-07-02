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
    /// Clase administradora de archivos XML, JSON y TXT.
    /// </summary>
    public class FileManager
    {
        public string path;

        public FileManager() { }
        public FileManager(string path)
        {
            this.path = path;
        }

        /// <summary>
        /// Método para desearilizar el archivo json de usuarios que esta incluido en el proyecto. 
        /// </summary>
        /// <returns>Devuelve una lista de usuarios.</returns>
        /// <exception cref="FileNotFoundException">Excepción de archivo no encontrado.</exception>
        /// <exception cref="IOException">Excepción al tener acceso para leer el archivo.</exception>
        /// <exception cref="JsonException">Excepción que se genera cuando se encuentra texto JSON no válido</exception>
        public List<UserLogin> DeserializarUsuarios()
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
                throw new FileNotFoundException($"El archivo {filePath} no fue encontrado: {ex.Message}");
            }
            catch (IOException ex)
            {
                throw new IOException($"Ocurrió un error al leer el archivo {filePath}: {ex.Message}");
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Error al deserializar el JSON: {ex.Message}");
            }
            return listaUsuarios;
        }

        /// <summary>
        /// Método para serializar la lista de electrodomésticos en archivo XML.
        /// </summary>
        /// <typeparam name="T">Tipo genérico.</typeparam>
        /// <param name="lista">Lista para serializar.</param>
        public void SerializarListaXML<T>(List<T> lista)
        {
            Serializadora<List<T>> serializadora = new Serializadora<List<T>>();          
            serializadora.Serializar(this.path, lista);
        }

        /// <summary>
        /// Método para deserializar la lista de electrodomésticos en archivo XML.
        /// </summary>
        /// <typeparam name="T">Tipo genérico.</typeparam>
        /// <returns>>Una lista deserializada.</returns>
        public List<T> DeserializarListaXML<T>()
        {
            Serializadora<List<T>> serializadora = new Serializadora<List<T>>();
            return serializadora.Deserializar(this.path);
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
            string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuariosE.log.txt");
            string info = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {apellido} - {nombre} - {legajo} - {correo} - {perfil}";
          
            File.AppendAllText(logFilePath, info + Environment.NewLine); // Escribe el mensaje de log en el archivo

            return info;
        }
    }
}
