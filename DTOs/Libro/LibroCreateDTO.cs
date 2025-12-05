using BibliotecaAPI.Entidades;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs.Libro
{
    public class LibroCreateDTO
    {
        [Required]
        [StringLength(250, ErrorMessage = "El campo {0} es requerido")]
        public required string Titulo { get; set; }
        public List<int> AutoresIds { get; set; } = [];
    }
}
