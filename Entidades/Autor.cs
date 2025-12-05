
using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.Entidades
{
    public class Autor
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} solo debe ser de {1} caraceteres o menos")]
        public required string Nombre { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(150, ErrorMessage = "El campo {0} solo debe ser de {1} caraceteres o menos")]
        public required string Apellidos { get; set; }
        public string? Identificacion { get; set; }
        public List<AutorLibro> Libros { get; set; } = new List<AutorLibro>();
    }
}
