namespace APP_TO_DO.Models.RegistroUsuario
{
    public class RegistroUsuarioResponse
    {
        public bool Success { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public int? Id { get; set; }
    }
}