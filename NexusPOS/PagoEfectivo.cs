using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class PagoEfectivo:MetodoPago
    {
        public override void Cobrar(decimal monto)
        {
            Console.WriteLine($"Cobrando {monto} en efectivo. Cambio entregado.");
        }
    }
}
