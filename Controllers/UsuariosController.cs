using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BibliotecaAPI.DTOs.Autorizacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    [Authorize]
    public class UsuariosController: ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;
        private readonly SignInManager<IdentityUser> signInManager;

        public UsuariosController(UserManager<IdentityUser> userManager, IConfiguration configuration, 
            SignInManager<IdentityUser> signInManager)
        {
            this.userManager = userManager;
            this.configuration = configuration;
            this.signInManager = signInManager;
        }

        [HttpPost("registro")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaAutenticacionDTO>> Registrar(CredencialesUsuarioDTO CUDTO)
        {
            var usuario = new IdentityUser
            {
                UserName = CUDTO.email,
                Email = CUDTO.email
            };

            var resultaro = await userManager.CreateAsync(usuario, CUDTO.Password);
            if (resultaro.Succeeded)
            {
                var respuestaAutenticacion = await ConstruirToken(CUDTO);
                return respuestaAutenticacion;
            }
            else
            {
                foreach (var error in resultaro.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return ValidationProblem();
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<RespuestaAutenticacionDTO>> Login(CredencialesUsuarioDTO CUDTO)
        {
            var usuario = await userManager.FindByEmailAsync(CUDTO.email);
            if (usuario is null)
            {
                return retornarloginincorrecto();
            }

            var resultado = await signInManager.CheckPasswordSignInAsync(usuario, CUDTO.Password!, lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                return await ConstruirToken(CUDTO);
            }
            else
            {
                return retornarloginincorrecto();
            }
        }

        private ActionResult retornarloginincorrecto()
        {
            ModelState.AddModelError(string.Empty, "login incorrecto");
            return ValidationProblem();
        }

        private async Task<RespuestaAutenticacionDTO> ConstruirToken(CredencialesUsuarioDTO CUDTO)
        {
            var claims = new List<Claim>
            {
                new Claim("email", CUDTO.email),
                new Claim("lo que yo quiera", "Cualquier valor")
            };

            var usuario = await userManager.FindByEmailAsync(CUDTO.email);
            var claimsDB = await userManager.GetClaimsAsync(usuario);

            claims.AddRange(claimsDB);

            var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["llavejwt"]));
            var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

            var expiracion = DateTime.UtcNow.AddYears(1);

            var tokenDeSeguridad = new JwtSecurityToken(issuer: null, audience: null, claims: claims,
                expires: expiracion, signingCredentials: credenciales);

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDeSeguridad);

            return new RespuestaAutenticacionDTO { Token = token, Expiracion = expiracion };
        }
    }
}
