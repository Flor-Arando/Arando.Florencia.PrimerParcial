using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Entidades
{
    /// <summary>
    /// Interfaz generica con restricciones.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ISerializa<T> where T : class
    {
        void Serializar(string filePath, T obj);

        T Deserializar(string filePath);
        
    }
}
