namespace APP_TO_DO.Models
{
    public class RecordatorioRequest
    {
        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public DateTime Fecha { get; set; }

        public bool Completado { get; set; }

        public int UsuarioId { get; set; }
    }
}