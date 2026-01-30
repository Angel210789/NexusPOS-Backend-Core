using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class Factura: IAlmacenable , IElectronico
    {
        public int Id { get; set; }
        public decimal Total { get; set; }
        public void Guardar() 
        {
            Console.WriteLine("Guardando factura...");
        }
        public void EnviarPorCorreo() 
        {
            Console.WriteLine("Enviando factura por correo");
        }
    }
}

