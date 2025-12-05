using Microsoft.EntityFrameworkCore;
using BibliotecaAPI.Entidades;

namespace BibliotecaAPI.Datos
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<AutorLibro> AutorLibros { get; set; }

    }
}
