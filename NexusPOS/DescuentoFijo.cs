using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class DescuentoFijo:Descuento
    {
        private decimal _montoFijo;
        public DescuentoFijo(decimal monto) 
        {
            _montoFijo = monto;
        }
        public override decimal Aplicar(decimal precioOriginal)
        {
            if (precioOriginal < _montoFijo)
            {
                return 0;
            }
            return precioOriginal - _montoFijo;
        }
    }
}
