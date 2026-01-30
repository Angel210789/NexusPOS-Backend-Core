using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class ProductoBebida:ProductoFisico
    {
        public int Mililitros { get; set; }
        public ProductoBebida(int id, string nombre, decimal precio,int mililitros) : base(id, nombre, precio) 
        {
            Mililitros=mililitros;
        }
    }
}
