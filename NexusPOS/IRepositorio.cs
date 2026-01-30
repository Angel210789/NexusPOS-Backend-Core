using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramacionOrientadaObjetos
{
    public interface IRepositorio<T> where T : class
    {
        void Agregar(T entidad);
        List<T> ObtenerTodos();
        T ObtenerPorId(int id);
        void Eliminar(int id);
    }
}
