using AutoMapper;
using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs.Autor;
using BibliotecaAPI.DTOs.Libro;
using BibliotecaAPI.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/libros")]
    [Authorize]
    public class LibroController : ControllerBase
    {
        private readonly AppDBContext context;
        private readonly IMapper mapper;

        public LibroController(AppDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IEnumerable<LibroDTO>> Get()
        {
            var libros = await context.Libros.ToListAsync();
            var librosDTO = mapper.Map<IEnumerable<LibroDTO>>(libros);
            return librosDTO;
        }

        [HttpGet("{id:int}", Name = "ObtenerLibro")]
        public async Task<ActionResult<LibroConAutorDTO>>Get(int id)
        {
            var libro = await context.Libros
                .Include(x => x.Autores)
                .ThenInclude(x => x.Autor)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (libro is null)
                return NotFound();
            var librosDTO = mapper.Map<LibroConAutorDTO>(libro);
            return librosDTO;
        }

        private void AsignarOrdenAutores(Libro libro)
        {
            if (libro.Autores is not null)
            {
                for (int i = 0; i < libro.Autores.Count; i++)
                {
                    libro.Autores[i].Orden = i;
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult>Post(LibroCreateDTO libroCDTO)
        {
            if (libroCDTO.AutoresIds is null || libroCDTO.AutoresIds.Count == 0)
            {
                ModelState.AddModelError(nameof(libroCDTO.AutoresIds), "No se puede crear un libro sin autores");
                return ValidationProblem();
            }

            var autoresIdsExisten = await context.Libros.Where(x => libroCDTO.AutoresIds
            .Contains(x.Id)).Select(x => x.Id).ToListAsync();

            if (autoresIdsExisten.Count != libroCDTO.AutoresIds.Count)
            {
                var autoresNoExisten = libroCDTO.AutoresIds.Except(autoresIdsExisten);
                var autoresNoExistenString = string.Join(",", autoresIdsExisten);
                var mensajeDeError = $"Los siguientes autores no existe: {autoresNoExistenString}";
                ModelState.AddModelError(nameof(libroCDTO.AutoresIds), mensajeDeError);
                return ValidationProblem();
            }

            var libro = mapper.Map<Libro>(libroCDTO);
            AsignarOrdenAutores(libro);
            context.Add(libro);
            await context.SaveChangesAsync();
            var libroDTO = mapper.Map<LibroDTO>(libro);
            return CreatedAtAction("ObtenerLibro", new { id = libro.Id }, libroDTO);
        }

        [HttpPut]
        public async Task<ActionResult<Libro>> Put(int id, LibroCreateDTO libroCDTO)
        {
            if (libroCDTO.AutoresIds is null || libroCDTO.AutoresIds.Count == 0)
            {
                ModelState.AddModelError(nameof(libroCDTO.AutoresIds), "No se puede crear un libro sin autroes");
                return ValidationProblem();
            }

            var autoresIdsExisten = await context.Libros.Where(x => libroCDTO.AutoresIds
            .Contains(x.Id)).Select(x => x.Id).ToListAsync();

            if (autoresIdsExisten.Count != libroCDTO.AutoresIds.Count)
            {
                var autoresNoExisten = libroCDTO.AutoresIds.Except(autoresIdsExisten);
                var autoresNoExistenString = string.Join(",", autoresIdsExisten);
                var mensajeDeError = $"Los siguientes autores no existe: {autoresNoExistenString}";
                ModelState.AddModelError(nameof(libroCDTO.AutoresIds), mensajeDeError);
                return ValidationProblem();
            }

            var libroDB = await context.Libros.Include(x => x.Autores).FirstOrDefaultAsync(x => x.Id == id);

            if (libroDB is null)
            {
                return NotFound();
            }

            libroDB = mapper.Map(libroCDTO, libroDB);
            AsignarOrdenAutores(libroDB);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]
        public async Task<ActionResult<Libro>> Delete(int id)
        {
            var registroBorrados = await context.Libros.Where(x => x.Id == id).ExecuteDeleteAsync();
            if (registroBorrados == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
