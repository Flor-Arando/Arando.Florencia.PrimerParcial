using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Entidades
{
    public interface ISerializar<T> where T : class
    {
        void Serializar(string filePath, T obj);

        T Deserializar(string filePath);
        
    }
}
