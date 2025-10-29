using Business.Interfaces.Base;
using Entity.Model;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController<T> : ControllerBase where T : Base
    {
        protected readonly IBaseBusiness<T> _business;

        protected BaseController(IBaseBusiness<T> business)
        {
            _business = business;
        }

        [HttpGet]
        public virtual async Task<IActionResult> GetAllAsync()
        {
            var result = await _business.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public virtual async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _business.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CreateAsync([FromBody] T entity)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _business.CreateAsync(entity);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = entity.Id }, entity);
        }

        [HttpPut("{id:int}")]
        public virtual async Task<IActionResult> UpdateAsync(int id, [FromBody] T entity)
        {
            if (id != entity.Id)
                return BadRequest("El ID del cuerpo no coincide con el de la URL.");

            await _business.UpdateAsync(entity);
            return NoContent();
        }

        [HttpPatch("{id:int}")]
        public virtual async Task<IActionResult> PatchAsync(int id, [FromBody] T entity)
        {
            await _business.PatchAsync(id, entity);
            return NoContent();
        }

        [HttpDelete("logic/{id:int}")]
        public virtual async Task<IActionResult> DeleteLogicAsync(int id)
        {
            await _business.DeleteLogicAsync(id);
            return NoContent();
        }

        [HttpDelete("permanent/{id:int}")]
        public virtual async Task<IActionResult> DeletePermanentAsync(int id)
        {
            await _business.DeletePermanentAsync(id);
            return NoContent();
        }
    }
}
