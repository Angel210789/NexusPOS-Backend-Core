using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace NexusPOS
{
   public class RepositorioSQL<T> : IRepositorio<T> where T : class
    {
        private NexusContext _context;

        public RepositorioSQL()
        {
            _context = new NexusContext();
        }

        public void Agregar(T entidad)
        {
            _context.Set<T>().Add(entidad);

            _context.SaveChanges();

            Console.WriteLine($"[SQL] Entidad {typeof(T).Name} guardada en BD.");
        }

        public List<T> ObtenerTodos()
        {
            return _context.Set<T>().ToList();
        }
    }
}
