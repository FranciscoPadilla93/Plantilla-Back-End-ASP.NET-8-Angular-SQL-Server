using Business.Services;
using Entities.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api_plantilla.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly RolService _service;

        public RolController(RolService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _service.GetAll();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var rol = await _service.GetById(id);
            if (rol == null) return NotFound();
            return Ok(rol);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Rol rol)
        {
            var (success, message, id) = await _service.Create(rol);
            if (success)
                return Ok(new { success, message, id });
            return BadRequest(new { success, message });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Rol rol)
        {
            if (rol == null || id != rol.IdRol)
                return BadRequest(new { success = false, message = "Datos inválidos o ID no coincide" });

            var (success, message) = await _service.Update(rol);

            if (success)
                return Ok(new { success, message });

            return BadRequest(new { success, message });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromBody] Rol rol)
        {
            if (rol == null || id != rol.IdRol)
                return BadRequest(new { success = false, message = "Datos inválidos o ID no coincide" });

            var (success, message) = await _service.Delete(id, rol.userDelete);

            if (success)
                return Ok(new { success, message });

            return BadRequest(new { success, message });
        }
    }
}
