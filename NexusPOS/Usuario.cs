namespace NexusPOS
{
    public class Usuario: INotificable
    {
        private INotificador _notificador;
        private string _password;
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        //COMPOSICIÓN: El usuario "tiene un" domicilio dentro.
        public Domicilio Direccion { get; set; }
        //Metodo constructor
        public Usuario()
        {
            // Inicializa cosas básicas si es necesario para evitar nulls
            Direccion = new Domicilio();
        }
        public Usuario(int idRecibido, string nombre, string email,string calle,string numero, INotificador notificacion)
        {
            Id = idRecibido;
            Nombre = nombre;
            Email = email;
            Direccion = new Domicilio { Calle=calle,Numero=numero};
            _notificador=notificacion;
        }

        // Metodo 1: Verifica si la contraseña ingresada es correcta y autoriza el acceso
        public bool Login(string PasswordIngresado)
        {

            if (string.IsNullOrEmpty(PasswordIngresado))
            {
                return false;
            }
            if (PasswordIngresado == _password)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Metodo 3: Valida que la nueva contraseña tenga al menos 5 caracteres antes de asignarla al campo privado.
        public void CambiarPassword(string nuevoPassword)
        {
            if (Validador.ValidarPassword(nuevoPassword))
            {
                _password = nuevoPassword;
            }
            else 
            {
                throw new PasswordInvalidoException("Error: La contraseña es muy corta.");
            }
            
        }

        // Metodo 2: Muestra la informacion del usuario y su correo
        public string RecuperarInformacion()
        {
            return $"Usuario: {Nombre} | Correo: {Email}";
        }
        public void EnviarAlerta(string mensaje) 
        {
            
            _notificador.Enviar(this.Email,mensaje);
        }
    }
}

