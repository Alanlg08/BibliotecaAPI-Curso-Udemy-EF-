namespace BibliotecaAPI.DTOs.Comentarios
{
    public class ComentarioDTO
    {
        public Guid Id { get; set; }
        public required string Cuerpo { get; set; }
        public DateTime FechaPublicacion { get; set; }

        public required string UsusarioId { get; set; }
        public required string UsuarioEmail { get; set; }
    }
}
