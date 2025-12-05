using BibliotecaAPI.Datos;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddAutoMapper(typeof(Program));
            builder.Services.AddControllers().AddNewtonsoftJson();
            builder.Services.AddDbContext<AppDBContext>(opt => opt.UseSqlServer("name=DefaulConnection"));

            var app = builder.Build();

            app.MapControllers();

            app.Run();
        }
    }
}
