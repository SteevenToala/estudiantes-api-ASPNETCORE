using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace APIestudiantes.Controllers
{
    [Route("api/estudiantes")]
    [ApiController]
    public class EstudentsController : ControllerBase
    {
        private readonly EstudianteService _service;

        public EstudentsController(EstudianteService service)
        {
            _service = service;
        }

        // GET: api/estudiantes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var estudiantes = await _service.GetAllAsync();
            return Ok(estudiantes);
        }

        // GET: api/estudiantes/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "El id debe ser mayor a 0" });

            var estudiante = await _service.GetByIdAsync(id);
            if (estudiante == null)
                return NotFound(new { message = "Estudiante no encontrado" });
            return Ok(estudiante);
        }

        // POST: api/estudiantes
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Estudiante estudiante)
        {
            if (estudiante == null)
                return BadRequest(new { message = "El cuerpo de la solicitud es obligatorio" });

            try
            {
                var creado = await _service.CreateAsync(estudiante);
                return CreatedAtAction(nameof(GetById), new { id = creado.id }, creado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/estudiantes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Estudiante estudiante)
        {
            if (id <= 0)
                return BadRequest(new { message = "El id debe ser mayor a 0" });

            if (estudiante == null)
                return BadRequest(new { message = "El cuerpo de la solicitud es obligatorio" });

            try
            {
                await _service.UpdateAsync(id, estudiante);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/estudiantes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "El id debe ser mayor a 0" });

            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
