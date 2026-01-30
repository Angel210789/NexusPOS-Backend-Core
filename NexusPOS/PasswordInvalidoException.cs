using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class PasswordInvalidoException: Exception
    {
        public PasswordInvalidoException(string mensaje) :base(mensaje) 
        {

        }
    }
}


