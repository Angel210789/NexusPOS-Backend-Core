using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class ItemVenta
    {
        public string Nombre { get; set; }
        public virtual decimal Precio { get; set; }
    }
}
