using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Clase que contiene excepciones personalizadas.
    /// </summary>
    public class ConfigManager : Exception
    {
        public ConfigManager(string message) : base(message) { }
        public ConfigManager(string message, Exception inner) : base(message, inner) { }
    }
}
