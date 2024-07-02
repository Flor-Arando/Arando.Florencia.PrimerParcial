using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Entidades
{
    /// <summary>
    /// Clase generica serializadora con restricciones para archivos xml.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Serializadora<T> : ISerializa<T> where T : class
    {
        public void Serializar(string filePath, T obj)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, obj);
                }
            }
            catch (Exception ex)
            {
                throw new Excepciones($"Error al serializar la lista de electrodomésticos en archivo XML. {ex.Message}");
            }          
        }

        public T Deserializar(string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                using (StreamReader reader = new StreamReader(filePath))
                {
                    return (T)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Excepciones($"Error al deserializar la lista de electrodomésticos desde el archivo XML. {ex.Message}");
            }           
        }
    }
}
