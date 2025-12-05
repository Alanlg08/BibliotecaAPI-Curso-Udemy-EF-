using AutoMapper;
using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs.Autor;
using BibliotecaAPI.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/autores-coleccion")]
    public class AutoresColeccionController : ControllerBase
    {
        private readonly AppDBContext context;
        private readonly IMapper mapper;

        public AutoresColeccionController(AppDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult>Post(IEnumerable<AutorCreateDTO> autorCDTO)
        {
            var autores = mapper.Map<IEnumerable<Autor>>(autorCDTO);
            context.AddRange(autores);
            await context.SaveChangesAsync();

            var autoresDTO = mapper.Map<IEnumerable<AutorDTO>>(autores);
            var ids = autores.Select(x => x.Id);
            var idsString = string.Join(",", ids);
            return CreatedAtAction("ObtenerAutoresPorIds", new { ids = idsString }, autorCDTO);
        }

        [HttpGet("{ids}", Name = "ObtenerAutoresPorIds")] //api/autores-coleccion/1,2,3
        public async Task<ActionResult<List<AutorConLibrosDTO>>>Get(string ids)
        {
            var idsColeccion = new List<int>();
            foreach (var id in ids.Split(","))
            {
                if (int.TryParse(id, out int idInt))
                {
                    idsColeccion.Add(idInt); 
                }
            }
            if (!idsColeccion.Any())
            {
                ModelState.AddModelError(nameof(ids), "Ningun id fue encontrado");
                return ValidationProblem();
            }

            var autores = await context.Autores
                .Include(x => x.Libros)
                .Where(x => idsColeccion.Contains(x.Id))
                .ToListAsync();

            if (autores.Count != idsColeccion.Count)
            {
                return NotFound();
            }
            var autoresDTO = mapper.Map<List<AutorConLibrosDTO>>(autores);
            return autoresDTO;
        }
    }
}
