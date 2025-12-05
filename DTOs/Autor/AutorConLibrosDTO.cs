using BibliotecaAPI.DTOs.Libro;

namespace BibliotecaAPI.DTOs.Autor
{
    public class AutorConLibrosDTO : AutorDTO
    {
        public List<LibroDTO> Libros { get; set; } = new List<LibroDTO>();
    }
}
