using DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace PuntoVenta.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class CategoriaController : ControllerBase
    {
        private readonly CategoriaService _categoriaService;
        public CategoriaController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetAll()
        {
            return Ok(await _categoriaService.GetAll());
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetByID(int id)
        {
            return Ok(await _categoriaService.GetByID(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Categoria categoria)
        {
            return Ok(await _categoriaService.Create(categoria));
        }

        [HttpPut]
        public async Task<IActionResult> Update(Categoria categoria)
        {
            return Ok(await _categoriaService.Update(categoria));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _categoriaService.Delete(id));
        }
    }
}
