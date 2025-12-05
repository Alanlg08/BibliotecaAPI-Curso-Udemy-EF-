using BibliotecaAPI.DTOs.Autor;

namespace BibliotecaAPI.DTOs.Libro
{
    public class LibroConAutorDTO : LibroDTO
    {
        public List<AutorDTO> Autores { get; set; } = new List<AutorDTO>();
    }
}
