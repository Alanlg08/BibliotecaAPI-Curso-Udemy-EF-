using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.Entidades
{
    public class Libro
    {
        public int Id { get; set; }
        [Required]
        [StringLength(250, ErrorMessage = "El campo {0} es requerido")]
        public required string Titulo { get; set; }
        public List<AutorLibro> Autores { get; set; } = new List<AutorLibro>();
        public List<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}
