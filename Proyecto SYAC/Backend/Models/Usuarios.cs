namespace Prueba.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public DateTime FechaRegistro { get; set; }
}
}
