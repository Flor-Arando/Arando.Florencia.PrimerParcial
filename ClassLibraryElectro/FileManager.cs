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
 
        public FileManager()
        {
            this.path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            this.path += "/serializar FrmCRUD/";
            //this.path += "/Electrodomésticos/";
        }

        /// <summary>
        /// Método para desearilizar el archivo Json de usuarios.
        /// </summary>
        /// <returns></returns>
        public List<UserLogin> DeserializarJSON()
        {
             
            List<UserLogin> listaUsuarios = new List<UserLogin>();
            using (StreamReader streamReader = new StreamReader(this.path + "MOCK_DATA.json"))
            {
                string usuariosJson = streamReader.ReadToEnd();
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
            string completa = this.path + "electros.xml";

            try
            {
                if(!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                using (StreamWriter sw = new StreamWriter(completa))
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Electrodomestico>));
                    xmlSerializer.Serialize(sw, electros);
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Error al serializar el archivo {completa}");
            }
        }

        /// <summary>
        /// Método para desearilizar el archivo XML en una lista.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<Electrodomestico> LeerLista()
        {          
            string completa = this.path + "electros.xml";
            List<Electrodomestico> lista = null;

            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                using (StreamReader sr = new StreamReader(completa))
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Electrodomestico>));
                    lista = (List<Electrodomestico>)xmlSerializer.Deserialize(sr);
                }
                return lista;
            }
            catch (Exception e)
            {
                throw new Exception($"Error al deserializar el archivo {completa}");
            }
        }

        public string Log(string apellido, string nombre, int legajo, string correo, string perfil)
        {
            // Define el archivo de log en el directorio de documentos 
            string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuarios.log.txt");

            string info = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {apellido} - {nombre} - {legajo} - {correo} - {perfil}";

            // Escribe el mensaje de log en el archivo
            File.AppendAllText(logFilePath, info + Environment.NewLine);

            return info;
        }

    }
}
