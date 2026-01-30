using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public interface INotificable
    {
        void EnviarAlerta(string mensaje);
    }
}
