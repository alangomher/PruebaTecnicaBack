using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Business.Interfaces;
using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs.Articulo;

namespace PruebaTecnica.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ArticulosController : ControllerBase
    {
        private readonly IArticuloService _articuloService;

        public ArticulosController(IArticuloService articuloService)
        {
            _articuloService = articuloService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ArticuloDto>>> GetArticulos()
        {
            var articulos = await _articuloService.GetAllAsync();
            return Ok(articulos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Articulo>> GetArticulo(int id)
        {
            var articulo = await _articuloService.GetByIdAsync(id);
            if (articulo == null) return NotFound();
            return Ok(articulo);
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<ActionResult<Articulo>> GetArticuloPorCodigo(string codigo)
        {
            var articulo = await _articuloService.GetByCodigoAsync(codigo);
            if (articulo == null) return NotFound();
            return Ok(articulo);
        }

        [HttpPost]
        public async Task<ActionResult<Articulo>> PostArticulo(RegisterArticulo data)
        {
            try
            {
                var nuevoArticulo = await _articuloService.CreateAsync(data);
                return CreatedAtAction(nameof(GetArticulo), new { id = nuevoArticulo.IdArticulo }, nuevoArticulo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> PutArticulo(UpdateArticulo data)
        {
            try
            {
                var articuloActualizado = await _articuloService.UpdateAsync(data);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] int nuevoStock)
        {
            var resultado = await _articuloService.UpdateStockAsync(id, nuevoStock);
            if (!resultado) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticulo(int id)
        {
            var resultado = await _articuloService.DeleteAsync(id);
            if (!resultado) return NotFound();
            return NoContent();
        }
    }
}
