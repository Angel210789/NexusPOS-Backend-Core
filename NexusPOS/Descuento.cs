using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public abstract class Descuento
    {
        public abstract decimal Aplicar(decimal precioOriginal);

    }
}
