using AutoMapper;
using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs.Comentarios;
using BibliotecaAPI.DTOs.Libro;
using BibliotecaAPI.Entidades;
using BibliotecaAPI.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/libros/{libroId:int}/comentarios")]
    [Authorize]
    public class ComentariosController : ControllerBase
    {
        private readonly AppDBContext context;
        private readonly IMapper mapper;
        private readonly IServiciosUsuarios servicioUsuarios;

        public ComentariosController(AppDBContext context, IMapper mapper, IServiciosUsuarios servicioUsuarios)
        {
            this.context = context;
            this.mapper = mapper;
            this.servicioUsuarios = servicioUsuarios;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComentarioDTO>>> Get(int libroId)
        {
            var existeLibro = await context.Libros.AnyAsync(x => x.Id == libroId);
            if (!existeLibro)
            {
                return NotFound();
            }
            var Comentarios = await context.Comentarios
                .Include(x => x.Usuario)
                .Where(x => x.LibroId == libroId)
                .OrderByDescending(x => x.FechaPublicacion)
                .ToListAsync();

            return mapper.Map<List<ComentarioDTO>>(Comentarios);
        }

        [HttpGet("{id}", Name = "ObtenerComentario")]
        public async Task<ActionResult<ComentarioDTO>>Get(Guid Id)
        {
            var comentario = await context.Comentarios
                .Include (x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == Id);
            if (comentario is null)
            {
                return NotFound();
            }
            return mapper.Map<ComentarioDTO>(comentario);
        }

        [HttpPost]
        public async Task<ActionResult>Post(int libroId, ComentarioCreateDTO comentarioCDTO)
        {
            var existeLibro = await context.Libros.FirstOrDefaultAsync(x => x.Id == libroId);
            if (existeLibro is null)
            {
                return NotFound();
            }

            var usuario = await servicioUsuarios.ObtenerUsuario();
            if (usuario is null)
            {
                return NotFound();
            }



            var comentario = mapper.Map<Comentario>(comentarioCDTO);
            comentario.LibroId = libroId;
            comentario.FechaPublicacion = DateTime.UtcNow;

            comentario.UsuarioId = usuario.Id;

            context.Add(comentario);
            await context.SaveChangesAsync();
            var comentarioDTO = mapper.Map<ComentarioDTO>(comentario);
            return CreatedAtAction("ObtenerComentario", new { id = comentario.Id, libroId }, comentarioDTO);
        }

        [HttpPatch]
        public async Task<ActionResult> Patch(Guid id, int libroDto, JsonPatchDocument<ComentarioPatchDTO> patchDto)
        {
            if (patchDto is null)
            {
                return BadRequest();
            }

            var existeLibro = await context.Libros.FirstOrDefaultAsync(x => x.Id == libroDto);
            
            if (existeLibro is null)
            {
                return NotFound();
            }

            var usuario = await servicioUsuarios.ObtenerUsuario();
            if (usuario is null)
            {
                return NotFound();
            }

            var comentarioDB = await context.Comentarios.FirstOrDefaultAsync(x => x.Id == id);
            if (comentarioDB is null)
            {
                return BadRequest();
            }

            if (comentarioDB.UsuarioId != usuario.Id)
            {
                return Forbid();
            }

            var comentarioPatchDto = mapper.Map<ComentarioPatchDTO>(patchDto);
            patchDto.ApplyTo(comentarioPatchDto, ModelState);
            var esValido = TryValidateModel(comentarioPatchDto);
            if (!esValido)
            {
                return ValidationProblem();
            }
            mapper.Map(comentarioPatchDto, comentarioDB);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult>Delete(Guid id, int libroId)
        {
            var existeLibro = await context.Libros.FirstOrDefaultAsync(x => x.Id == libroId);
            if (existeLibro is null)
            {
                return NotFound();
            }

            var usuario = await servicioUsuarios.ObtenerUsuario();
            if (usuario is null)
            {
                return NotFound();
            }


            var comentarioDB = await context.Comentarios.FirstOrDefaultAsync(x => x.Id == id);
            if (comentarioDB is null)
                return NotFound();

            if (comentarioDB.UsuarioId != usuario.Id)
                return Forbid();

            context.Remove(comentarioDB);
            await context.SaveChangesAsync();
            return NoContent();
        }

    }
}
