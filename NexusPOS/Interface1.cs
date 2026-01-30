using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NexusPOS
{
    // LA INTERFAZ (El Contrato Genérico)
    public interface IRepositorio<T>
    {
        void Agregar(T entidad);
        List<T> ObtenerTodos(); // Agregué este para que podamos ver qué guardamos
    }

    // LA IMPLEMENTACIÓN (La Memoria Genérica)
    
}