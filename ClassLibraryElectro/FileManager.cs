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

namespace Entidades //  ClassLibraryElectro
{
    public class FileManager
    {
        public string path;
        public FileManager() { }

        public FileManager(string path)
        {
            this.path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            this.path += "/Electro serializado";

            if (!Directory.Exists(this.path))
                Directory.CreateDirectory(this.path);

            this.path += "/" + path;

        }

        public void SerializarJSON(List<Electrodomestico> electrodomesticos)
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;

            using (StreamWriter streamWriter = new StreamWriter(this.path + ".json"))
            {
                string objJson = JsonSerializer.Serialize(electrodomesticos, opciones);

                streamWriter.WriteLine(objJson);
            }
        }


        public List<UserLogin> DeserializarJSON()
        {
            this.path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            this.path += "/serializar FrmCRUD/";

            List<UserLogin> listaUsuarios = new List<UserLogin>();
            using (StreamReader streamReader = new StreamReader(this.path + "MOCK_DATA.json"))
            {
                string usuariosJson = streamReader.ReadToEnd();
                listaUsuarios = JsonSerializer.Deserialize<List<UserLogin>>(usuariosJson);
            }
            return listaUsuarios;

        }

        public List<Electrodomestico> DeserializarElectroJSON()
        {
            this.path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            this.path += "/Electro serializado/";

            List<Electrodomestico> listaElectrodomesticos = new List<Electrodomestico>();
            using (StreamReader streamReader = new StreamReader(this.path + "electrodomesticos.json"))
            {
                string productosJson = streamReader.ReadToEnd();
                //  listaElectrodomesticos = (List<Electrodomestico>)JsonSerializer.Deserialize(productosJson, typeof(List<Electrodomestico>));
                listaElectrodomesticos = JsonSerializer.Deserialize<List<Electrodomestico>>(productosJson);

            }
            return listaElectrodomesticos;
        }

        public void SerializarTipoJSON<T>(string ruta, T objeto)
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;
            string obJson = JsonSerializer.Serialize(objeto, opciones);
            File.WriteAllText(ruta, obJson); // lo guarda en escritorio
            Console.WriteLine(obJson);
        }

        public T DeserializarTipoJSON<T>(string ruta)
        {
            string obJson = File.ReadAllText(ruta);
            T objeto = JsonSerializer.Deserialize<T>(obJson);

            return objeto;

            Console.WriteLine(objeto);
        }

        //static
        public void SerializarAXML<T>(string ruta, T objeto)
        {
            using (StreamWriter streamWriter = new StreamWriter(ruta))
            {
                XmlSerializer objSerializador = new XmlSerializer(typeof(T));
                objSerializador.Serialize(streamWriter, objeto);
            }
        }

        public T DeserializarAXML<T>(string ruta)
            where T : class
        {
            using (StreamReader streamReader = new StreamReader(ruta))
            {
                XmlSerializer objSerializador = new XmlSerializer(typeof(T));
                T objeto = objSerializador.Deserialize(streamReader) as T;
                return objeto;
            }
        }


    }
}
