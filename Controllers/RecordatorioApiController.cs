using Microsoft.AspNetCore.Mvc;
using APP_TO_DO.Models;

namespace APP_TO_DO.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecordatorioApiController : ControllerBase
    {
        // GET: api/RecordatorioApi
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                mensaje = "Lista de todos los recordatorios"
            });
        }

        // GET: api/RecordatorioApi/1
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(new
            {
                mensaje = "Recordatorio encontrado",
                id = id
            });
        }

        // POST: api/RecordatorioApi
        [HttpPost]
        public IActionResult Post([FromBody] Recordatorio recordatorio)
        {
            return Ok(new
            {
                mensaje = "Recordatorio agregado correctamente",
                datos = recordatorio
            });
        }

        // PUT: api/RecordatorioApi/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Recordatorio recordatorio)
        {
            return Ok(new
            {
                mensaje = "Recordatorio actualizado correctamente",
                id = id,
                datos = recordatorio
            });
        }

        // DELETE: api/RecordatorioApi/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok(new
            {
                mensaje = "Recordatorio eliminado correctamente",
                id = id
            });
        }
    }
}