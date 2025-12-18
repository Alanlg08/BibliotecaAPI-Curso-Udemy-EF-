using AutoMapper;
using BibliotecaAPI.DTOs.Autor;
using BibliotecaAPI.DTOs.Comentarios;
using BibliotecaAPI.DTOs.Libro;
using BibliotecaAPI.Entidades;
using Microsoft.IdentityModel.Tokens;

namespace BibliotecaAPI.Utilidades
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            //Entidad -> DTO
            CreateMap<Autor, AutorDTO>()
                .ForMember(dto => dto.NombreCompleto, 
                config => config.MapFrom(autor => MapearNombreYApellidoAutor(autor)));

            CreateMap<Autor, AutorConLibrosDTO>()
                .ForMember(dto => dto.NombreCompleto,
                config => config.MapFrom(autor => MapearNombreYApellidoAutor(autor)));

            CreateMap<AutorCreateDTO, Autor>();
            //Con el ReverseMap el mapeo puede ir de autor a autorPatch y viceversa
            CreateMap<Autor, AutorPatchDTO>().ReverseMap();

            CreateMap<AutorLibro, LibroDTO>()
                .ForMember(dto => dto.Id, config => config.MapFrom(ent => ent.LibroId))
                .ForMember(dto => dto.Titulo, config => config.MapFrom(ent => ent.Libro!.Titulo));

            CreateMap<Libro, LibroDTO>();

            CreateMap<LibroCreateDTO, Libro>()
                .ForMember(ent => ent.Autores,
                config => config.MapFrom(
                    dto => dto.AutoresIds.Select(id => new AutorLibro { AutorId = id })));

            CreateMap<Libro, LibroConAutorDTO>();

            CreateMap<AutorLibro, AutorDTO>()
                .ForMember(dto => dto.Id, config => config.MapFrom(ent => ent.AutorId))
                .ForMember(dto => dto.NombreCompleto, config => config
                .MapFrom(ent => MapearNombreYApellidoAutor(ent.Autor!)));

            CreateMap<LibroCreateDTO, AutorLibro>()
                .ForMember(ent => ent.Libro, config => config
                .MapFrom(dto => new Libro { Titulo = dto.Titulo }));

            CreateMap<ComentarioCreateDTO, Comentario>();
            CreateMap<Comentario, ComentarioDTO>()
                .ForMember(ent => ent.UsuarioEmail, config => config
                .MapFrom(dto => dto.Usuario!.Email));
            CreateMap<ComentarioPatchDTO, Comentario>().ReverseMap();

        }

        private string MapearNombreYApellidoAutor(Autor autor) => $"{autor.Nombre} {autor.Apellidos}";
    }
}
