using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class Validador
    {
        public static bool ValidarPassword(string password) 
        {
            return password.Length >= 5;
        }
    }
}
