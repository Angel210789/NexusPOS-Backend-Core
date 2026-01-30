namespace NexusPOS
{
    public class RepositorioMemoria<T> : IRepositorio<T>
    {
        private List<T> _datos = new List<T>();

        public void Agregar(T entidad)
        {
            _datos.Add(entidad);
            // typeof(T).Name nos dice el nombre de la clase (ej: "Usuario" o "ProductoFisico")
            Console.WriteLine($"[DB] Guardando {typeof(T).Name} en memoria...");
        }

        public List<T> ObtenerTodos()
        {
            return _datos;
        }
    }
}