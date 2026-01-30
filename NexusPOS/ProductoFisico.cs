using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace NexusPOS
{
    public class ProductoFisico : ItemVenta ,INotificable
    {
        //Propiedades privadas (Encapsulamiento)
        private decimal _precio;

        private int _stock;

        //Propiedades estaticas
        public static int TotalProductos;

        public static decimal TasaIVA = 1.16m;
        // Atributos (Estado)
        public int Id { get; private set; }
        public ProductoFisico()
        {
            // Se deja vacío. EF Core lo usará para instanciar el objeto.
        }
        //Metodo constructor
        public ProductoFisico(int idRecibido, string nombre, decimal precioRecibido)
        {
            Id = idRecibido;
            Nombre = nombre;
            Precio = precioRecibido;
            TotalProductos += 1;
        }
        public override decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("El precio no puede ser negativo");
                }
                else
                {
                    _precio = value;
                }
            }
        }

        public int Stock
        {
            get { return _stock; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: El stock no puede ser negativo.");
                }
                else
                {
                    _stock = value;
                }
            }
        }

        // Metodo (Comportamiento)

        // Metodo 1: Una acción que devuelve información calculada
        // Se usa la palabra virtual despues de public para darle
        // permiso a sus clases hijos de modificar su metodo
        public virtual decimal CalcularPrecioConIVA()
        {

            return Precio * TasaIVA; // La 'm' indica que es un literal decimal
        }

        //Metodo 2: Una acción que modifica el estado interno del objeto
        public void DisminuirStock(int cantidad)
        {
            if (cantidad > Stock)
            {
                throw new ArgumentOutOfRangeException("Error :No hay suficiente stock disponile");
            }
            else
            {
                Stock = Stock - cantidad;
            }
        }
        public void EnviarAlerta(string mensaje) 
        {
            ServicioNotificacion notificacion = new ServicioNotificacion();
            notificacion.Enviar("ADMIN_ALMACEN", mensaje);
        }
    }
}


