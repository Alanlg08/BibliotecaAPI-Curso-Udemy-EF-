using AutoMapper;
using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs.Autor;
using BibliotecaAPI.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/autores-coleccion")]
    [Authorize]
    public class AutoresController : ControllerBase
    {
        private readonly AppDBContext context;
        private readonly IMapper mapper;

        public AutoresController(AppDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IEnumerable<AutorDTO>> Get()
        {
            var autores = await context.Autores.ToListAsync();
            var autoresDTO = mapper.Map<IEnumerable<AutorDTO>>(autores);
            return autoresDTO;
        }

        [HttpGet("{id:int}", Name = "ObtenerAutor")] //api/autores/1
        public async Task<ActionResult<AutorConLibrosDTO>>Get(int id)
        {
            var autor = await context.Autores
                .Include(x => x.Libros)
                .ThenInclude(x => x.Libro)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (autor is null)
            {
                return NotFound();
            }
            var autorDTO = mapper.Map<AutorConLibrosDTO>(autor);
            return autorDTO;
        }

        [HttpPost]
        public async Task<ActionResult>Post(AutorCreateDTO autorCDTO)
        {
            var autor = mapper.Map<Autor>(autorCDTO);
            context.Add(autor);
            await context.SaveChangesAsync();
            var autorDTO = mapper.Map<AutorDTO>(autor);
            return CreatedAtAction("ObtenerAutor", new { id = autor.Id }, autorDTO);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult>Put(int Id, AutorCreateDTO autorCDTO)
        {
            var autor = mapper.Map<Autor>(autorCDTO);
            autor.Id = Id;
            context.Update(autor);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult>Delete(int id)
        {
            var eliminar = await context.Autores.Where(x => x.Id == id).ExecuteDeleteAsync();
            if(eliminar == 0)
                return NotFound();
            return NoContent();
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Patch(int id, JsonPatchDocument<AutorPatchDTO> patchDto)
        {
            if (patchDto is null)
            {
                return BadRequest();
            }

            var autorDB = await context.Autores.FirstOrDefaultAsync(x => x.Id == id);

            if (autorDB is null)
            {
                return BadRequest();
            }

            var autorPatchDTO = mapper.Map<AutorPatchDTO>(autorDB);
            patchDto.ApplyTo(autorPatchDTO, ModelState);
            var esvalido = TryValidateModel(autorPatchDTO);
            if (!esvalido)
            {
                return ValidationProblem();
            }
            mapper.Map(autorPatchDTO, autorDB);
            await context.SaveChangesAsync();
            return NoContent();
        }

    }
}
