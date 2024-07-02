using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    /// <summary>
    /// Interfaz no genérica para electrodomésticos.
    /// </summary>
    internal interface IElectrodomestico
    {
        string ModoEncendido();
        string ModoApagado();    
    }
}
