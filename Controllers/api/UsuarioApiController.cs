using APP_TO_DO.Models.RegistroUsuario;
using APP_TO_DO.Services;
using Microsoft.AspNetCore.Mvc;

namespace APP_TO_DO.Controllers.api
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosApiController : ControllerBase
    {
        private readonly RegistroUsuarioService _registroUsuarioService;

        public UsuariosApiController(
            RegistroUsuarioService registroUsuarioService)
        {
            _registroUsuarioService = registroUsuarioService;
        }

        [HttpPost("registro")]
        public IActionResult Registrar(
            [FromBody] RegistroUsuarioRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new RegistroUsuarioResponse
                {
                    Success = false,
                    Mensaje = "Las contraseñas no coinciden",
                    Id = null
                });
            }

            var resultado = _registroUsuarioService.Registrar(request);

            if (!resultado.Success)
            {
                return Conflict(resultado);
            }

            return Ok(resultado);
        }
    }
}