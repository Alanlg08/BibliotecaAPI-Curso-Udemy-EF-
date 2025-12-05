using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs.Autor
{
    public class AutorCreateDTO
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} solo debe ser de {1} caraceteres o menos")]
        public required string Nombre { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} solo debe ser de {1} caraceteres o menos")]
        public required string Apellidos { get; set; }
        public string? Identificacion { get; set; }
    }
}
