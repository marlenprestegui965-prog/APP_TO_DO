//Alan Angeles Anaya
//Esta API se encarga de autenticar el acceso de los usuarios al sistema.
//Recibe como entrada el nombre de usuario y la contraseña, verifica que
//las credenciales sean válidas mediante el servicio de autenticación y
//devuelve un resultado indicando si el inicio de sesión fue correcto o si las credenciales son incorrectas.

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
