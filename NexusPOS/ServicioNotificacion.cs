using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class ServicioNotificacion: INotificador
    {
        public void Enviar(string destino,string mensaje) 
        {
            Console.WriteLine($"Enviando notificacion a {destino}: {mensaje}");
        }
    }
}



