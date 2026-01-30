using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class DescuentoPorcentaje:Descuento
    {
        private decimal _porcentaje;
        public DescuentoPorcentaje(decimal porcentajeRecibido) 
        {
            _porcentaje = porcentajeRecibido;
        }
        public override decimal Aplicar(decimal precioOriginal)
        {
            decimal montoADescontar=precioOriginal * _porcentaje;
            return precioOriginal - montoADescontar;
        }
    }
}
