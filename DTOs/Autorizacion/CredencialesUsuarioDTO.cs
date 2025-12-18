using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs.Autorizacion
{
    public class CredencialesUsuarioDTO
    {
        [Required]
        [EmailAddress]
        public required string email { get; set; }
        [Required]
        public string? Password { get; set; }
    }
}
