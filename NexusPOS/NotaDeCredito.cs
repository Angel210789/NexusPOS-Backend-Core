using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class NotaDeCredito:IAlmacenable
    {
        public void Guardar() 
        {
            Console.WriteLine("Guardando nota de credito...");
        }
    }
}

