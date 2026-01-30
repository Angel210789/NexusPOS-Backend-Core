using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    internal class PagoTransferencia:MetodoPago
    {
        public override void Cobrar(decimal monto)
        {
            Console.WriteLine($"Validando transferencia de {monto} en el sistema bancario...");
        }
    }
}
