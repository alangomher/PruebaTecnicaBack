using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Business.Interfaces;
using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs.Articulo;
using PruebaTecnica.Entities.DTOs.Tienda;

namespace PruebaTecnica.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TiendasController : ControllerBase
    {
        private readonly ITiendaService _tiendaService;

        public TiendasController(ITiendaService tiendaService)
        {
            _tiendaService = tiendaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TiendaDto>>> GetTiendas()
        {
            var tiendas = await _tiendaService.GetAllAsync();

            return Ok(tiendas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tienda>> GetTienda(int id)
        {
            var tienda = await _tiendaService.GetByIdAsync(id);
            if (tienda == null) return NotFound();
            return Ok(tienda);
        }

        [HttpPost]
        public async Task<ActionResult<Tienda>> PostTienda(Tienda tienda)
        {
            try
            {
                var nuevaTienda = await _tiendaService.CreateAsync(tienda);
                return CreatedAtAction(nameof(GetTienda), new { id = nuevaTienda.IdTienda }, nuevaTienda);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> PutTienda(UpdateTienda tienda)
        {
            try
            {
                await _tiendaService.UpdateAsync(tienda);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTienda(int id)
        {
            var resultado = await _tiendaService.DeleteAsync(id);
            if (!resultado) return NotFound();
            return NoContent();
        }
    }
}