using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    //se le coloca el nombre abstract para obligar a
    //Fuerzas a los hijos a tener comportamiento.
    //Evitas que alguien cree objetos que no tienen sentido.
    public abstract class MetodoPago
    {
        public abstract void Cobrar(decimal monto);
    }
}
