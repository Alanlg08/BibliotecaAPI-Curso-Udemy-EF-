using System.Text;
using BibliotecaAPI.Datos;
using BibliotecaAPI.Servicios;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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


            builder.Services.AddHttpContextAccessor();

            //CONFIGURAMOS EL IDENTITY PARA AGREGARLO, IGUAL LA CONEXCION CON LAS TABLAS A BD
            builder.Services.AddIdentityCore<IdentityUser>()
                .AddEntityFrameworkStores<AppDBContext>()
                .AddDefaultTokenProviders();

            //CONFIGURAMOS UN SERVICIO PARA PODER REGISTRAR USUARIOS
            builder.Services.AddScoped<UserManager<IdentityUser>>();
            //CONFIGURAMOS UN SERVICIO PARA PODER AUTENTICAR USUARIOS
            builder.Services.AddScoped<SignInManager<IdentityUser>>();
            //NOS PERMITE ACCEDER AL CONTEXTO HTTP DESDE CUALQUIER CLASE
            builder.Services.AddAuthentication().AddJwtBearer(opt =>
            {
                //ES PARA QUE ASPNET CORE NO CAMBIE EL NOMBRE DE LOS CLAIMS
                opt.MapInboundClaims = false;
                //SE INDICA QUE SE TOMA EN CUENTA AL TOMAR EL TOKEN
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    //EMISOR DEL TOKEN
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    //VALIDAR TIEMPO DE VIDA DEL TOKEN
                    ValidateLifetime = true,
                    //VALIDAR LLAVE SECRETA DEL TOKEN Y CONFIGURARLA
                    ValidateIssuerSigningKey = true,
                    //
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["llavejwt"])),
                    ClockSkew = TimeSpan.Zero //Para no tener problemas en la diferencia de tiempo en la creacion

                };
            });

            builder.Services.AddTransient<IServiciosUsuarios, ServiciosUsuarios>();

            var app = builder.Build();

            app.MapControllers();

            app.Run();
        }
    }
}
