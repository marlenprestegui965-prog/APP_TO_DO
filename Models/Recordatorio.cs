namespace APP_TO_DO.Models
{
    public class Recordatorio
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public DateTime Fecha { get; set; }

        public bool Completado { get; set; }

        public int UsuarioId { get; set; }
    }
}