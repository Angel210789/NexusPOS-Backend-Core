using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class Proveedor
    {
        public string Id { get; set; }
        public string NombreEmpresa { get; set; }
        public Domicilio Direccion { get; set; }
        public Proveedor() 
        {
            Direccion = new Domicilio();
        }
    }
}
