using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class Medicamento:ProductoFisico
    {
        public Medicamento(int id, string nombre, decimal precio) : base(id, nombre, precio) 
        {

        }
        // Se usa la palabra override despues de public para poder
        // MODIFICAR su metodo de la clase Padre
        public override decimal CalcularPrecioConIVA()
        {
            return Precio;
        }
    }
}
