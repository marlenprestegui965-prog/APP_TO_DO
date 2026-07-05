using Microsoft.AspNetCore.Mvc;
using APP_TO_DO.Models;
using APP_TO_DO.Services;

namespace APP_TO_DO.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginApiController : ControllerBase
    {
        private readonly AuthService _authService;

        public LoginApiController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public IActionResult Login(LoginRequest request)
        {
            bool valido = _authService.ValidarUsuario(request.Usuario, request.Password);

            if (valido)
            {
                return Ok(new
                {
                    success = true,
                    mensaje = "Inicio de sesión correcto"
                });
            }

            return Unauthorized(new
            {
                success = false,
                mensaje = "Usuario o contraseña incorrectos"
            });
        }
    }
}
