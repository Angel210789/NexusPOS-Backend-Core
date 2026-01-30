using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    public class DocumentoVenta
    {
        public decimal Total { get; set; }
        public DocumentoVenta(decimal totalInicial) 
        {
            Total = totalInicial;
        }
        public void CalcularFinal(Descuento descuento) 
        {
            Total = descuento.Aplicar(Total);
        }
    }
}
